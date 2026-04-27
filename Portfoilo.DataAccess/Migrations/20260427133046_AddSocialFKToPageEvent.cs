using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portfoilo.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddSocialFKToPageEvent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SocialId",
                table: "PageEvents",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PageEvents_SocialId",
                table: "PageEvents",
                column: "SocialId");

            migrationBuilder.AddForeignKey(
                name: "FK_PageEvents_Socials_SocialId",
                table: "PageEvents",
                column: "SocialId",
                principalTable: "Socials",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PageEvents_Socials_SocialId",
                table: "PageEvents");

            migrationBuilder.DropIndex(
                name: "IX_PageEvents_SocialId",
                table: "PageEvents");

            migrationBuilder.DropColumn(
                name: "SocialId",
                table: "PageEvents");
        }
    }
}
