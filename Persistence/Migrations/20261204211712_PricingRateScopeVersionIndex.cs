using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PricingRateScopeVersionIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_PricingRates_Kind_SpecificationCode_City_VersionNumber",
                table: "PricingRates",
                columns: new[] { "Kind", "SpecificationCode", "City", "VersionNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PricingRates_Kind_SpecificationCode_City_VersionNumber",
                table: "PricingRates");
        }
    }
}
