using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portfoilo.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectClickAndPageClosed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProjectId",
                table: "PageEvents",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "PageEvents");
        }
    }
}
