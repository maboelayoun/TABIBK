using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TABIBK.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAppointmentQueueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Appointments_TimeSlotId",
                table: "Appointments");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_TimeSlotId",
                table: "Appointments",
                column: "TimeSlotId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_TimeSlotId_QueueNumber",
                table: "Appointments",
                columns: new[] { "TimeSlotId", "QueueNumber" },
                unique: true,
                filter: "[QueueNumber] IS NOT NULL AND [Status] <> 3");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Appointments_QueueNumber",
                table: "Appointments",
                sql: "[QueueNumber] IS NULL OR [QueueNumber] > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Appointments_TimeSlotId",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_TimeSlotId_QueueNumber",
                table: "Appointments");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Appointments_QueueNumber",
                table: "Appointments");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_TimeSlotId",
                table: "Appointments",
                column: "TimeSlotId",
                unique: true);
        }
    }
}
