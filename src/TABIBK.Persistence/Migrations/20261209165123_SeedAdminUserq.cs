using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TABIBK.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdminUserq : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 12, 9, 19, 49, 36, 566, DateTimeKind.Local).AddTicks(1473));
        }
    }
}
