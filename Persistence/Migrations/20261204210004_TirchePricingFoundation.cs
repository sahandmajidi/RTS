using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TirchePricingFoundation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PricingRates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Kind = table.Column<int>(type: "integer", nullable: false),
                    SpecificationCode = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Unit = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Currency = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: ""),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    ValidUntil = table.Column<DateOnly>(type: "date", nullable: true),
                    Source = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    RecordedBy = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    VersionNumber = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PricingRates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TircheProducts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: false),
                    SalesUnit = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TircheProducts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PriceCalculations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TrackingCode = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    Mode = table.Column<int>(type: "integer", nullable: false),
                    TircheProductId = table.Column<int>(type: "integer", nullable: false),
                    ProductCodeSnapshot = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ProductTitleSnapshot = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CurrencySnapshot = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    LengthMeters = table.Column<decimal>(type: "numeric(12,4)", precision: 12, scale: 4, nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "numeric(20,2)", precision: 20, scale: 2, nullable: false),
                    AmountPerMeter = table.Column<decimal>(type: "numeric(20,2)", precision: 20, scale: 2, nullable: false),
                    CalculatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceCalculations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceCalculations_TircheProducts_TircheProductId",
                        column: x => x.TircheProductId,
                        principalTable: "TircheProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductRecipeComponents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TircheProductId = table.Column<int>(type: "integer", nullable: false),
                    Kind = table.Column<int>(type: "integer", nullable: false),
                    SpecificationCode = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Unit = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    QuantityPerMeter = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    WastePercent = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductRecipeComponents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductRecipeComponents_TircheProducts_TircheProductId",
                        column: x => x.TircheProductId,
                        principalTable: "TircheProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PriceCalculationLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PriceCalculationId = table.Column<int>(type: "integer", nullable: false),
                    PricingRateId = table.Column<int>(type: "integer", nullable: true),
                    Kind = table.Column<int>(type: "integer", nullable: false),
                    SpecificationCode = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    TitleSnapshot = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    UnitSnapshot = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    CurrencySnapshot = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(20,6)", precision: 20, scale: 6, nullable: false),
                    RateAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    LineAmount = table.Column<decimal>(type: "numeric(20,2)", precision: 20, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceCalculationLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceCalculationLines_PriceCalculations_PriceCalculationId",
                        column: x => x.PriceCalculationId,
                        principalTable: "PriceCalculations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PriceCalculationLines_PricingRates_PricingRateId",
                        column: x => x.PricingRateId,
                        principalTable: "PricingRates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PriceCalculationLines_PriceCalculationId",
                table: "PriceCalculationLines",
                column: "PriceCalculationId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceCalculationLines_PricingRateId",
                table: "PriceCalculationLines",
                column: "PricingRateId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceCalculations_CalculatedAtUtc",
                table: "PriceCalculations",
                column: "CalculatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_PriceCalculations_TircheProductId",
                table: "PriceCalculations",
                column: "TircheProductId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceCalculations_TrackingCode",
                table: "PriceCalculations",
                column: "TrackingCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PricingRates_CreatedAtUtc",
                table: "PricingRates",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_PricingRates_Kind_SpecificationCode_City_ValidFrom",
                table: "PricingRates",
                columns: new[] { "Kind", "SpecificationCode", "City", "ValidFrom" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductRecipeComponents_TircheProductId_SortOrder",
                table: "ProductRecipeComponents",
                columns: new[] { "TircheProductId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_TircheProducts_Code",
                table: "TircheProducts",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TircheProducts_IsEnabled",
                table: "TircheProducts",
                column: "IsEnabled");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PriceCalculationLines");

            migrationBuilder.DropTable(
                name: "ProductRecipeComponents");

            migrationBuilder.DropTable(
                name: "PriceCalculations");

            migrationBuilder.DropTable(
                name: "PricingRates");

            migrationBuilder.DropTable(
                name: "TircheProducts");
        }
    }
}
