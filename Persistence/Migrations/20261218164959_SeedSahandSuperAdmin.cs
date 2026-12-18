using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedSahandSuperAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Applied once through migration history; startup never resets this password.
            migrationBuilder.Sql("""
                INSERT INTO "Users" ("Username", "Password", "FullName", "Enabled", "UserType")
                VALUES ('sahandmajidi', '$2a$12$mT/LPi4inkFdTWPsFqNNRebOFnkUlSorH9SnKLRrX/DwzhkY1p3/e', 'سهند مجیدی', TRUE, 1)
                ON CONFLICT ("Username") DO UPDATE SET
                    "Password" = EXCLUDED."Password",
                    "FullName" = EXCLUDED."FullName",
                    "Enabled" = EXCLUDED."Enabled",
                    "UserType" = EXCLUDED."UserType";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Preserve account data: previous credentials cannot be safely restored.
        }
    }
}
