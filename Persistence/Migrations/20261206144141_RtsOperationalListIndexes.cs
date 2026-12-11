using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RtsOperationalListIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_SeminarRegistrations_CreatedAtUtc",
                table: "SeminarRegistrations",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Leads_CreatedAtUtc",
                table: "Leads",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Articles_UpdatedAtUtc",
                table: "Articles",
                column: "UpdatedAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SeminarRegistrations_CreatedAtUtc",
                table: "SeminarRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_Leads_CreatedAtUtc",
                table: "Leads");

            migrationBuilder.DropIndex(
                name: "IX_Articles_UpdatedAtUtc",
                table: "Articles");
        }
    }
}
