using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portfoilo.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddIsPublishedToProject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPublished",
                table: "Projects",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPublished",
                table: "Projects");
        }
    }
}
