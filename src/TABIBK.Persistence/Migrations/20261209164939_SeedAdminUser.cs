using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TABIBK.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdminUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedDate", "Email", "FullName", "IsActive", "IsVerified", "PasswordHash", "PhoneNumber", "Role", "UpdatedDate" },
                values: new object[] { 1, new DateTime(2026, 12, 9, 19, 49, 36, 566, DateTimeKind.Local).AddTicks(1473), "admin@tabibk.com", "محمود ابوالعيون", true, true, "$2a$11$FRjMRyGoeiI5h / W62 / HNu.4rmNJI0 / RKPfKnaLnwRWEhqY.jekzwW", "99999999", 1, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
