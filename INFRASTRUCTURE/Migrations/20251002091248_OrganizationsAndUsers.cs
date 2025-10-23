using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INFRASTRUCTURE.Migrations
{
    /// <inheritdoc />
    public partial class OrganizationsAndUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ApplicatoinUserId",
                table: "Organizations",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_ApplicatoinUserId",
                table: "Organizations",
                column: "ApplicatoinUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Organizations_ApplicationUsers_ApplicatoinUserId",
                table: "Organizations",
                column: "ApplicatoinUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Organizations_ApplicationUsers_ApplicatoinUserId",
                table: "Organizations");

            migrationBuilder.DropIndex(
                name: "IX_Organizations_ApplicatoinUserId",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "ApplicatoinUserId",
                table: "Organizations");
        }
    }
}
