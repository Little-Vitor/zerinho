using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ExpenseService.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "expenses");

            migrationBuilder.CreateTable(
                name: "categories",
                schema: "expenses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Icon = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Color = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    TripId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "expense_attachments",
                schema: "expenses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExpenseId = table.Column<Guid>(type: "uuid", nullable: false),
                    FileUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    FileName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expense_attachments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "expense_participants",
                schema: "expenses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExpenseId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ShareAmount = table.Column<decimal>(type: "numeric(12,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expense_participants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "expenses",
                schema: "expenses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TripId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    ExpenseDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Location = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    PaidBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Settled = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expenses", x => x.Id);
                });

            migrationBuilder.InsertData(
                schema: "expenses",
                table: "categories",
                columns: new[] { "Id", "Color", "Icon", "IsDefault", "Name", "TripId" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), "#F2994A", "restaurant", true, "Alimentação", null },
                    { new Guid("00000000-0000-0000-0000-000000000002"), "#2F80ED", "directions_car", true, "Transporte", null },
                    { new Guid("00000000-0000-0000-0000-000000000003"), "#9B51E0", "hotel", true, "Hospedagem", null },
                    { new Guid("00000000-0000-0000-0000-000000000004"), "#27AE60", "hiking", true, "Passeios", null },
                    { new Guid("00000000-0000-0000-0000-000000000005"), "#EB5757", "shopping_bag", true, "Compras", null },
                    { new Guid("00000000-0000-0000-0000-000000000006"), "#828282", "category", true, "Outros", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_categories_TripId",
                schema: "expenses",
                table: "categories",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_expense_attachments_ExpenseId",
                schema: "expenses",
                table: "expense_attachments",
                column: "ExpenseId");

            migrationBuilder.CreateIndex(
                name: "IX_expense_participants_ExpenseId",
                schema: "expenses",
                table: "expense_participants",
                column: "ExpenseId");

            migrationBuilder.CreateIndex(
                name: "IX_expense_participants_ExpenseId_UserId",
                schema: "expenses",
                table: "expense_participants",
                columns: new[] { "ExpenseId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_expenses_TripId",
                schema: "expenses",
                table: "expenses",
                column: "TripId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "categories",
                schema: "expenses");

            migrationBuilder.DropTable(
                name: "expense_attachments",
                schema: "expenses");

            migrationBuilder.DropTable(
                name: "expense_participants",
                schema: "expenses");

            migrationBuilder.DropTable(
                name: "expenses",
                schema: "expenses");
        }
    }
}
