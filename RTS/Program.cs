using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.FileProviders;
using Persistence;
using RTS.Infrastructure;
using Services;
using Services.Common;
using Services.Common.Caching;
using Web.Common.Extensions;
using System.Net;
using System.Security.Cryptography;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>(optional: true);
}
RtsDatabaseConfiguration.AddLocalEnvironment(builder.Configuration, builder.Environment.ContentRootPath);
builder.Configuration.AddEnvironmentVariables();

if (args.Any(arg => arg is "--migrate" or "--migration-status"))
{
    if (args.Length != 1)
    {
        Console.Error.WriteLine("Run --migrate or --migration-status alone.");
        Environment.ExitCode = 2;
        return;
    }
    builder.Services.AddDbContext<RtsDbContext>(options =>
        options.UseNpgsql(RtsDatabaseConfiguration.GetConnectionString(builder.Configuration)));
    await using var command = builder.Build();
    Environment.ExitCode = await MigrationCommand.RunAsync(command.Services, apply: args[0] == "--migrate");
    return;
}

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.ForwardLimit = 1;
    foreach (var proxyAddress in builder.Configuration.GetSection("ForwardedHeaders:KnownProxies").Get<string[]>() ?? [])
    {
        if (IPAddress.TryParse(proxyAddress, out var proxy))
            options.KnownProxies.Add(proxy);
    }
});

builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.HttpOnly = HttpOnlyPolicy.Always;
    options.Secure = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.MinimumSameSitePolicy = SameSiteMode.Lax;
});

var keyRingPath = builder.Configuration["DataProtection:KeyRingPath"];
var dataProtection = builder.Services.AddDataProtection().SetApplicationName("RTS");
if (!string.IsNullOrWhiteSpace(keyRingPath))
{
    Directory.CreateDirectory(keyRingPath);
    dataProtection.PersistKeysToFileSystem(new DirectoryInfo(keyRingPath));
}

builder.Services.AddRazorPages();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        }));
});
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<PublicReadCache>();

var connectionString = RtsDatabaseConfiguration.GetConnectionString(builder.Configuration);

builder.Services.AddCommonApplicationServices<RtsDbContext>(
    builder.Configuration,
    options => options.UseNpgsql(connectionString),
    typeof(PersistenceDummy).Assembly,
    typeof(ServicesDummy).Assembly,
    typeof(Program).Assembly);

builder.Services.AddScoped<ITimeService, RtsTimeService>();
builder.Services.AddScoped<RtsMediaStorage>();

var app = builder.Build();

// Every deployment/restart checks history. Only unapplied, reviewed-safe migrations run.
// Stop before seeders and HTTP startup if migration validation or execution fails.
if (await MigrationCommand.RunAsync(app.Services, apply: true) != 0)
{
    Environment.ExitCode = 1;
    await app.DisposeAsync();
    return;
}

if (!app.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(keyRingPath))
    app.Logger.LogWarning("No durable Data Protection key ring is configured; antiforgery tokens may not survive restarts or multiple replicas.");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IDb>();
    RtsMenuSeeder.Seed(db);
    RtsContentSeeder.Seed(db);
    RtsAssessmentSeeder.Seed(db);
    RtsDiagnosticSeeder.Seed(db);
    RtsCmsSeeder.Seed(db);
    RtsPricingSeeder.Seed(db);
}

// Configure the HTTP request pipeline.
app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseCookiePolicy();

app.Use(async (context, next) =>
{
    var cspNonce = Convert.ToBase64String(RandomNumberGenerator.GetBytes(18));
    context.Items["CspNonce"] = cspNonce;
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    context.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; base-uri 'self'; object-src 'none'; frame-ancestors 'none'; form-action 'self'; " +
        "img-src 'self' data:; font-src 'self'; style-src 'self'; style-src-attr 'none'; " +
        "script-src 'self' 'nonce-" + cspNonce + "'; script-src-attr 'none'; connect-src 'self'";
    if (context.Request.Path.StartsWithSegments("/App") ||
        context.Request.Path.Equals("/Login", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.Headers["Cache-Control"] = "no-store";
    }
    await next();
});

var webRootPath = app.Environment.WebRootPath ?? Path.Combine(app.Environment.ContentRootPath, "wwwroot");
var uploadedMediaPath = Path.Combine(webRootPath, "uploads", "media");
Directory.CreateDirectory(uploadedMediaPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadedMediaPath),
    RequestPath = "/uploads/media",
    OnPrepareResponse = context =>
    {
        context.Context.Response.Headers["Cache-Control"] = "public,max-age=31536000,immutable";
    }
});

app.Use(async (context, next) =>
{
    var extension = Path.GetExtension(context.Request.Path.Value ?? string.Empty);
    var isStaticAsset = extension is ".css" or ".js" or ".png" or ".webp" or ".ico" or ".svg" or ".woff" or ".woff2";
    if (context.Request.Query.ContainsKey("v") && isStaticAsset)
    {
        context.Response.OnStarting(() =>
        {
            if (context.Response.StatusCode == StatusCodes.Status200OK)
                context.Response.Headers["Cache-Control"] = "public,max-age=31536000,immutable";
            return Task.CompletedTask;
        });
    }

    await next();
});

app.UseRouting();
app.UseRateLimiter();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
    .WithStaticAssets();

app.Run();
