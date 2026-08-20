using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthService.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUserApprovalFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApprovalTokenHash",
                schema: "auth",
                table: "users",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                schema: "auth",
                table: "users",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                schema: "auth",
                table: "users",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_users_ApprovalTokenHash",
                schema: "auth",
                table: "users",
                column: "ApprovalTokenHash",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_users_ApprovalTokenHash",
                schema: "auth",
                table: "users");

            migrationBuilder.DropColumn(
                name: "ApprovalTokenHash",
                schema: "auth",
                table: "users");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                schema: "auth",
                table: "users");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                schema: "auth",
                table: "users");
        }
    }
}
