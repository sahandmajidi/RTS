using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RtsSeminarEventsAndRegistration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SeminarEvents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PosterMediaId = table.Column<int>(type: "integer", nullable: true),
                    Title = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Slug = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Summary = table.Column<string>(type: "character varying(800)", maxLength: 800, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Venue = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    StartsAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndsAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RegistrationOpensAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RegistrationClosesAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Capacity = table.Column<int>(type: "integer", nullable: false),
                    ReservedSeats = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    SeoTitle = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    SeoDescription = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PublishedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeminarEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeminarEvents_MediaAssets_PosterMediaId",
                        column: x => x.PosterMediaId,
                        principalTable: "MediaAssets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "SeminarSpeakers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PhotoMediaId = table.Column<int>(type: "integer", nullable: true),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    JobTitle = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Bio = table.Column<string>(type: "character varying(800)", maxLength: 800, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeminarSpeakers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeminarSpeakers_MediaAssets_PhotoMediaId",
                        column: x => x.PhotoMediaId,
                        principalTable: "MediaAssets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "SeminarRegistrations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SeminarEventId = table.Column<int>(type: "integer", nullable: false),
                    TrackingCode = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    ContactName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    NormalizedPhone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Company = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    JobTitle = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    StatusChangedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeminarRegistrations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeminarRegistrations_SeminarEvents_SeminarEventId",
                        column: x => x.SeminarEventId,
                        principalTable: "SeminarEvents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SeminarEventSpeakers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SeminarEventId = table.Column<int>(type: "integer", nullable: false),
                    SeminarSpeakerId = table.Column<int>(type: "integer", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeminarEventSpeakers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeminarEventSpeakers_SeminarEvents_SeminarEventId",
                        column: x => x.SeminarEventId,
                        principalTable: "SeminarEvents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SeminarEventSpeakers_SeminarSpeakers_SeminarSpeakerId",
                        column: x => x.SeminarSpeakerId,
                        principalTable: "SeminarSpeakers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SeminarEvents_PosterMediaId",
                table: "SeminarEvents",
                column: "PosterMediaId");

            migrationBuilder.CreateIndex(
                name: "IX_SeminarEvents_Slug",
                table: "SeminarEvents",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SeminarEvents_Status_StartsAtUtc",
                table: "SeminarEvents",
                columns: new[] { "Status", "StartsAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_SeminarEventSpeakers_SeminarEventId_SeminarSpeakerId",
                table: "SeminarEventSpeakers",
                columns: new[] { "SeminarEventId", "SeminarSpeakerId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SeminarEventSpeakers_SeminarEventId_SortOrder",
                table: "SeminarEventSpeakers",
                columns: new[] { "SeminarEventId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_SeminarEventSpeakers_SeminarSpeakerId",
                table: "SeminarEventSpeakers",
                column: "SeminarSpeakerId");

            migrationBuilder.CreateIndex(
                name: "IX_SeminarRegistrations_SeminarEventId_NormalizedPhone",
                table: "SeminarRegistrations",
                columns: new[] { "SeminarEventId", "NormalizedPhone" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SeminarRegistrations_SeminarEventId_Status_CreatedAtUtc",
                table: "SeminarRegistrations",
                columns: new[] { "SeminarEventId", "Status", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_SeminarRegistrations_TrackingCode",
                table: "SeminarRegistrations",
                column: "TrackingCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SeminarSpeakers_PhotoMediaId",
                table: "SeminarSpeakers",
                column: "PhotoMediaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SeminarEventSpeakers");

            migrationBuilder.DropTable(
                name: "SeminarRegistrations");

            migrationBuilder.DropTable(
                name: "SeminarSpeakers");

            migrationBuilder.DropTable(
                name: "SeminarEvents");
        }
    }
}
