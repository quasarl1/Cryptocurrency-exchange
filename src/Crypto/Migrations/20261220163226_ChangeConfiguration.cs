using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Crypto.Migrations
{
    /// <inheritdoc />
    public partial class ChangeConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId1",
                table: "authUsers",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_authUsers_UserId1",
                table: "authUsers",
                column: "UserId1",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_authUsers_users_UserId1",
                table: "authUsers",
                column: "UserId1",
                principalTable: "users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_authUsers_users_UserId1",
                table: "authUsers");

            migrationBuilder.DropIndex(
                name: "IX_authUsers_UserId1",
                table: "authUsers");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "authUsers");
        }
    }
}
