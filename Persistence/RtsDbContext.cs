using Microsoft.EntityFrameworkCore;
using Persistence.Common;
using Entities;
using Entities.Pricing;
using Entities.Assessment;
using Entities.Content;
using Entities.Seminars;
using Entities.Administration;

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
    public DbSet<TircheZigzagSpecification> TircheZigzagSpecifications { get; set; } = null!;
    public DbSet<PriceCalculation> PriceCalculations { get; set; } = null!;
    public DbSet<PriceCalculationLine> PriceCalculationLines { get; set; } = null!;
    public DbSet<AssessmentTemplate> AssessmentTemplates { get; set; } = null!;
    public DbSet<AssessmentSection> AssessmentSections { get; set; } = null!;
    public DbSet<AssessmentQuestion> AssessmentQuestions { get; set; } = null!;
    public DbSet<AssessmentOption> AssessmentOptions { get; set; } = null!;
    public DbSet<AssessmentSubmission> AssessmentSubmissions { get; set; } = null!;
    public DbSet<AssessmentAnswer> AssessmentAnswers { get; set; } = null!;
    public DbSet<AssessmentScore> AssessmentScores { get; set; } = null!;
    public DbSet<Lead> Leads { get; set; } = null!;
    public DbSet<LeadActivity> LeadActivities { get; set; } = null!;
    public DbSet<ContentCategory> ContentCategories { get; set; } = null!;
    public DbSet<MediaAsset> MediaAssets { get; set; } = null!;
    public DbSet<Article> Articles { get; set; } = null!;
    public DbSet<GalleryItem> GalleryItems { get; set; } = null!;
    public DbSet<SeminarEvent> SeminarEvents { get; set; } = null!;
    public DbSet<SeminarSpeaker> SeminarSpeakers { get; set; } = null!;
    public DbSet<SeminarEventSpeaker> SeminarEventSpeakers { get; set; } = null!;
    public DbSet<SeminarRegistration> SeminarRegistrations { get; set; } = null!;
    public DbSet<AdminOperationAudit> AdminOperationAudits { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RtsDbContext).Assembly);
    }
}
