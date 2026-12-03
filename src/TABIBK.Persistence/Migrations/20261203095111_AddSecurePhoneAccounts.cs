using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TABIBK.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSecurePhoneAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserOtps_UserId",
                table: "UserOtps");

            migrationBuilder.AddColumn<bool>(
                name: "HasHashedPassword",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPhoneVerified",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "NormalizedPhoneNumber",
                table: "Users",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Users",
                type: "rowversion",
                rowVersion: true,
                nullable: false);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "UserOtps",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(6)",
                oldMaxLength: 6);

            migrationBuilder.AddColumn<int>(
                name: "FailedAttempts",
                table: "UserOtps",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Purpose",
                table: "UserOtps",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "UserOtps",
                type: "rowversion",
                rowVersion: true,
                nullable: false);

            migrationBuilder.Sql("""
                UPDATE u SET [NormalizedPhoneNumber] = N'+20' + nationalNumber.[Number]
                FROM [Users] AS u
                CROSS APPLY (VALUES (TRANSLATE(u.[PhoneNumber], N'٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹', N'01234567890123456789'))) AS digits([Number])
                CROSS APPLY (VALUES (REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
                    digits.[Number], N' ', N''), N'-', N''), N'(', N''), N')', N''), NCHAR(9), N''), NCHAR(10), N''), NCHAR(13), N''), NCHAR(160), N''))) AS compact([Number])
                CROSS APPLY (VALUES (CASE
                    WHEN compact.[Number] LIKE N'+20%' THEN SUBSTRING(compact.[Number], 4, 40)
                    WHEN compact.[Number] LIKE N'0020%' THEN SUBSTRING(compact.[Number], 5, 40)
                    WHEN compact.[Number] LIKE N'20%' AND LEN(compact.[Number]) = 12 THEN SUBSTRING(compact.[Number], 3, 40)
                    ELSE compact.[Number] END)) AS localNumber([Number])
                CROSS APPLY (VALUES (CASE WHEN LEN(localNumber.[Number]) = 11 AND localNumber.[Number] LIKE N'0%'
                    THEN SUBSTRING(localNumber.[Number], 2, 10) ELSE localNumber.[Number] END)) AS nationalNumber([Number])
                WHERE LEN(u.[PhoneNumber]) <= 40 AND LEN(nationalNumber.[Number]) = 10
                    AND nationalNumber.[Number] LIKE N'1%'
                    AND nationalNumber.[Number] COLLATE Latin1_General_100_BIN2 NOT LIKE N'%[^0-9]%';

                IF EXISTS (SELECT 1 FROM [Users] WHERE [NormalizedPhoneNumber] IS NOT NULL
                    GROUP BY [NormalizedPhoneNumber] HAVING COUNT(*) > 1)
                    THROW 51000, 'Resolve duplicate normalized TABIBK account phone numbers before applying this migration.', 1;

                UPDATE [UserOtps] SET [Code] = N'', [IsUsed] = 1;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Users_NormalizedPhoneNumber",
                table: "Users",
                column: "NormalizedPhoneNumber",
                unique: true,
                filter: "[NormalizedPhoneNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserOtps_UserId_CreatedDate",
                table: "UserOtps",
                columns: new[] { "UserId", "CreatedDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_NormalizedPhoneNumber",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_UserOtps_UserId_CreatedDate",
                table: "UserOtps");

            migrationBuilder.DropColumn(
                name: "HasHashedPassword",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsPhoneVerified",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "NormalizedPhoneNumber",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FailedAttempts",
                table: "UserOtps");

            migrationBuilder.DropColumn(
                name: "Purpose",
                table: "UserOtps");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "UserOtps");

            migrationBuilder.Sql("UPDATE [UserOtps] SET [Code] = N'', [IsUsed] = 1 WHERE LEN([Code]) > 6;");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "UserOtps",
                type: "nvarchar(6)",
                maxLength: 6,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512);

            migrationBuilder.CreateIndex(
                name: "IX_UserOtps_UserId",
                table: "UserOtps",
                column: "UserId");
        }
    }
}
