using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portfoilo.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RefactorPageEventFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DurationSeconds",
                table: "PageEvents");

            migrationBuilder.DropColumn(
                name: "ScrollDepth",
                table: "PageEvents");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DurationSeconds",
                table: "PageEvents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScrollDepth",
                table: "PageEvents",
                type: "int",
                nullable: true);
        }
    }
}
