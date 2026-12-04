using Microsoft.EntityFrameworkCore;
using Persistence.Common;
using Entities;
using Entities.Pricing;

namespace Persistence;

/// <summary>
/// Application database context for RTS.
/// Common security and user tables are inherited from <see cref="CommonDbContext"/>.
/// Domain-specific DbSets can be added here as the platform modules are introduced.
/// </summary>
public sealed class RtsDbContext(DbContextOptions<RtsDbContext> options) : CommonDbContext(options)
{
    public DbSet<PublicContentPage> PublicContentPages { get; set; } = null!;
    public DbSet<ServicePackage> ServicePackages { get; set; } = null!;
    public DbSet<TircheProduct> TircheProducts { get; set; } = null!;
    public DbSet<ProductRecipeComponent> ProductRecipeComponents { get; set; } = null!;
    public DbSet<PricingRate> PricingRates { get; set; } = null!;
    public DbSet<PriceCalculation> PriceCalculations { get; set; } = null!;
    public DbSet<PriceCalculationLine> PriceCalculationLines { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RtsDbContext).Assembly);
    }
}
