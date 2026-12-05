using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TABIBK.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class addIconeURLforspecialization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IconUrl",
                table: "Specializations",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IconUrl",
                table: "Specializations");
        }
    }
}
