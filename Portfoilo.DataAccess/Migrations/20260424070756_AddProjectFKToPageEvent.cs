using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portfoilo.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectFKToPageEvent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_PageEvents_ProjectId",
                table: "PageEvents",
                column: "ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_PageEvents_Projects_ProjectId",
                table: "PageEvents",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PageEvents_Projects_ProjectId",
                table: "PageEvents");

            migrationBuilder.DropIndex(
                name: "IX_PageEvents_ProjectId",
                table: "PageEvents");
        }
    }
}
