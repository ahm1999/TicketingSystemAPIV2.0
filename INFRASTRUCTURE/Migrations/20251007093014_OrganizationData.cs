using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INFRASTRUCTURE.Migrations
{
    /// <inheritdoc />
    public partial class OrganizationData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Organizations_ApplicationUsers_ApplicatoinUserId",
                table: "Organizations");

            migrationBuilder.RenameColumn(
                name: "ApplicatoinUserId",
                table: "Organizations",
                newName: "OwnerId");

            migrationBuilder.RenameIndex(
                name: "IX_Organizations_ApplicatoinUserId",
                table: "Organizations",
                newName: "IX_Organizations_OwnerId");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Organizations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Organizations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "status",
                table: "Organizations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Organizations_ApplicationUsers_OwnerId",
                table: "Organizations",
                column: "OwnerId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Organizations_ApplicationUsers_OwnerId",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "status",
                table: "Organizations");

            migrationBuilder.RenameColumn(
                name: "OwnerId",
                table: "Organizations",
                newName: "ApplicatoinUserId");

            migrationBuilder.RenameIndex(
                name: "IX_Organizations_OwnerId",
                table: "Organizations",
                newName: "IX_Organizations_ApplicatoinUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Organizations_ApplicationUsers_ApplicatoinUserId",
                table: "Organizations",
                column: "ApplicatoinUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
