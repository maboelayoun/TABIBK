using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TABIBK.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateClinicForBookingSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Clinics",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Governorate",
                table: "Clinics",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "City",
                table: "Clinics",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<decimal>(
                name: "ConsultationFee",
                table: "Clinics",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Latitude",
                table: "Clinics",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Longitude",
                table: "Clinics",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PatientsPerHour",
                table: "Clinics",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clinics_ConsultationFee",
                table: "Clinics",
                sql: "[ConsultationFee] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clinics_Latitude",
                table: "Clinics",
                sql: "[Latitude] IS NULL OR [Latitude] BETWEEN -90 AND 90");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clinics_Longitude",
                table: "Clinics",
                sql: "[Longitude] IS NULL OR [Longitude] BETWEEN -180 AND 180");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clinics_PatientsPerHour",
                table: "Clinics",
                sql: "[PatientsPerHour] BETWEEN 1 AND 6");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Clinics_ConsultationFee",
                table: "Clinics");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Clinics_Latitude",
                table: "Clinics");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Clinics_Longitude",
                table: "Clinics");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Clinics_PatientsPerHour",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "ConsultationFee",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "PatientsPerHour",
                table: "Clinics");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Clinics",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Governorate",
                table: "Clinics",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "City",
                table: "Clinics",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }
    }
}
