using Microsoft.EntityFrameworkCore;
using Persistence;
using RTS.Infrastructure;
using Services;
using Services.Common;
using Web.Common.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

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
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
    .WithStaticAssets();

app.Run();
