using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Persistence;
using RTS.Infrastructure;
using Services;
using Services.Common;
using Web.Common.Extensions;
using System.Net;

var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
    builder.Configuration.AddUserSecrets<Program>(optional: true);
}
builder.Configuration.AddEnvironmentVariables();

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

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required.");

builder.Services.AddCommonApplicationServices<RtsDbContext>(
    builder.Configuration,
    options => options.UseNpgsql(connectionString),
    typeof(PersistenceDummy).Assembly,
    typeof(ServicesDummy).Assembly,
    typeof(Program).Assembly);

builder.Services.AddScoped<ITimeService, RtsTimeService>();
builder.Services.AddScoped<RtsMediaStorage>();

var app = builder.Build();

if (!app.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(keyRingPath))
    app.Logger.LogWarning("No durable Data Protection key ring is configured; antiforgery tokens may not survive restarts or multiple replicas.");

if (bool.TryParse(app.Configuration["AdminSeed:Enabled"], out var adminSeedEnabled) && adminSeedEnabled)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<IDb>();
    RtsAdminSeeder.Seed(db, app.Configuration);
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IDb>();
    RtsMenuSeeder.Seed(db);
    RtsContentSeeder.Seed(db);
    RtsAssessmentSeeder.Seed(db);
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
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    await next();
});

app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = context =>
    {
        if (context.Context.Request.Path.StartsWithSegments("/uploads/media"))
            context.Context.Response.Headers["Cache-Control"] = "public,max-age=31536000,immutable";
        else if (context.Context.Request.Query.ContainsKey("v"))
            context.Context.Response.Headers["Cache-Control"] = "public,max-age=31536000,immutable";
    }
});

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
    .WithStaticAssets();

app.Run();
