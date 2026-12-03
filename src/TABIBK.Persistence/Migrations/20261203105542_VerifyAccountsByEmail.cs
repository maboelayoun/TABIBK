using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TABIBK.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class VerifyAccountsByEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsEmailVerified",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "NormalizedEmail",
                table: "Users",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true,
                collation: "Latin1_General_100_BIN2");

            // Preserve pending email registrations that have an unambiguous address.
            migrationBuilder.Sql("""
                WITH pending AS (
                    SELECT u.Id, LOWER(LTRIM(RTRIM(u.Email)) COLLATE Latin1_General_100_BIN2) AS Address
                    FROM dbo.Users AS u
                    WHERE u.IsActive = 0 AND u.IsVerified = 0
                        AND LEN(LTRIM(RTRIM(u.Email))) <= 254 AND u.Email LIKE N'_%@_%'
                        AND EXISTS (SELECT 1 FROM dbo.UserOtps AS o
                            WHERE o.UserId = u.Id AND o.Purpose = 0 AND o.IsUsed = 0 AND o.ExpiresAt > SYSUTCDATETIME())
                ),
                candidates AS (
                    SELECT Id, Address, COUNT(*) OVER (PARTITION BY Address) AS Matches
                    FROM pending
                )
                UPDATE u SET NormalizedEmail = c.Address
                FROM dbo.Users AS u
                INNER JOIN candidates AS c ON c.Id = u.Id
                WHERE c.Matches = 1;

                UPDATE dbo.UserOtps SET IsUsed = 1, Code = N''
                WHERE Purpose IN (1, 2, 3) AND IsUsed = 0;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Users_NormalizedEmail",
                table: "Users",
                column: "NormalizedEmail",
                unique: true,
                filter: "[NormalizedEmail] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE dbo.UserOtps SET IsUsed = 1, Code = N'' WHERE Purpose IN (4, 5) AND IsUsed = 0;");

            migrationBuilder.DropIndex(
                name: "IX_Users_NormalizedEmail",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsEmailVerified",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "NormalizedEmail",
                table: "Users");
        }
    }
}
