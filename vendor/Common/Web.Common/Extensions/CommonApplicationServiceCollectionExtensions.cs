using System.Reflection;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NetCore.AutoRegisterDi;
using Persistence.Common;
using Services.Common;

namespace Web.Common.Extensions;

public static class CommonApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddCommonApplicationServices<TDbContext>(
        this IServiceCollection services,
        IConfiguration configuration,
        params Assembly[] applicationAssemblies)
        where TDbContext : DbContext, IDb
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required.");

        return services.AddCommonApplicationServices<TDbContext>(
            configuration,
            options => options.UseSqlServer(connectionString),
            applicationAssemblies);
    }

    public static IServiceCollection AddCommonApplicationServices<TDbContext>(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<DbContextOptionsBuilder> configureDatabase,
        params Assembly[] applicationAssemblies)
        where TDbContext : DbContext, IDb
    {
        ArgumentNullException.ThrowIfNull(configureDatabase);

        services.AddDbContext<TDbContext>(configureDatabase);
        services.AddScoped<IDb>(provider => provider.GetRequiredService<TDbContext>());
        services.AddHttpContextAccessor();

        var assemblies = new[]
            {
                typeof(IDb).Assembly,
                typeof(CommonDbContext).Assembly,
                typeof(CommonApplicationServiceCollectionExtensions).Assembly
            }
            .Concat(applicationAssemblies)
            .Distinct()
            .ToArray();

        services.RegisterAssemblyPublicNonGenericClasses(assemblies)
            .Where(type => type != typeof(TDbContext)
                           && !type.IsAbstract
                           && !typeof(ITagHelper).IsAssignableFrom(type)
                           && !typeof(ISingleInstance).IsAssignableFrom(type))
            .AsPublicImplementedInterfaces(ServiceLifetime.Scoped);

        services.RegisterAssemblyPublicNonGenericClasses(assemblies)
            .Where(type => !type.IsAbstract && !typeof(ITagHelper).IsAssignableFrom(type)
                           && typeof(ISingleInstance).IsAssignableFrom(type))
            .AsPublicImplementedInterfaces(ServiceLifetime.Singleton);

        return services;
    }
}
