using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TABIBK.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateClinicLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "City",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "Governorate",
                table: "Clinics");

            migrationBuilder.AddColumn<int>(
                name: "DistrictId",
                table: "Clinics",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GovernorateId",
                table: "Clinics",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VillageId",
                table: "Clinics",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clinics_DistrictId",
                table: "Clinics",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_Clinics_GovernorateId",
                table: "Clinics",
                column: "GovernorateId");

            migrationBuilder.CreateIndex(
                name: "IX_Clinics_VillageId",
                table: "Clinics",
                column: "VillageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Clinics_Districts_DistrictId",
                table: "Clinics",
                column: "DistrictId",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clinics_Governorates_GovernorateId",
                table: "Clinics",
                column: "GovernorateId",
                principalTable: "Governorates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clinics_Villages_VillageId",
                table: "Clinics",
                column: "VillageId",
                principalTable: "Villages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clinics_Districts_DistrictId",
                table: "Clinics");

            migrationBuilder.DropForeignKey(
                name: "FK_Clinics_Governorates_GovernorateId",
                table: "Clinics");

            migrationBuilder.DropForeignKey(
                name: "FK_Clinics_Villages_VillageId",
                table: "Clinics");

            migrationBuilder.DropIndex(
                name: "IX_Clinics_DistrictId",
                table: "Clinics");

            migrationBuilder.DropIndex(
                name: "IX_Clinics_GovernorateId",
                table: "Clinics");

            migrationBuilder.DropIndex(
                name: "IX_Clinics_VillageId",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "DistrictId",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "GovernorateId",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "VillageId",
                table: "Clinics");

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Clinics",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Governorate",
                table: "Clinics",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }
    }
}
