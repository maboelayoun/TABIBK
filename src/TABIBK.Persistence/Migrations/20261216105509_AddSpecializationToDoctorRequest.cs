using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TABIBK.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSpecializationToDoctorRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_DoctorRequests_SpecializationId",
                table: "DoctorRequests",
                column: "SpecializationId");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorRequests_Specializations_SpecializationId",
                table: "DoctorRequests",
                column: "SpecializationId",
                principalTable: "Specializations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoctorRequests_Specializations_SpecializationId",
                table: "DoctorRequests");

            migrationBuilder.DropIndex(
                name: "IX_DoctorRequests_SpecializationId",
                table: "DoctorRequests");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedDate", "Email", "FullName", "IsActive", "IsVerified", "PasswordHash", "PhoneNumber", "Role", "UpdatedDate" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@tabibk.com", "محمود ابوالعيون", true, true, "$2a$11$FRjMRyGoeiI5h / W62 / HNu.4rmNJI0 / RKPfKnaLnwRWEhqY.jekzwW", "99999999", 1, null });
        }
    }
}
