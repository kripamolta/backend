using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Admissionportal.Migrations
{
    /// <inheritdoc />
    public partial class InterviewFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Marks",
                table: "Applications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "Applications",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Marks",
                table: "Applications");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "Applications");
        }
    }
}
