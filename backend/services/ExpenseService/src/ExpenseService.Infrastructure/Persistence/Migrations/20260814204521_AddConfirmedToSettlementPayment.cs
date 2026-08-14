using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseService.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddConfirmedToSettlementPayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // defaultValue: true para que pagamentos JÁ REGISTRADOS antes dessa feature
            // (sem fluxo de confirmação) sejam tratados como já confirmados, e não
            // reapareçam como "aguardando confirmação". A partir de agora, novos
            // pagamentos são sempre criados com Confirmed = false explicitamente
            // pelo código (SettlementPayment.ctor), então esse default só afeta o histórico.
            migrationBuilder.AddColumn<bool>(
                name: "Confirmed",
                schema: "expenses",
                table: "settlement_payments",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ConfirmedAt",
                schema: "expenses",
                table: "settlement_payments",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Confirmed",
                schema: "expenses",
                table: "settlement_payments");

            migrationBuilder.DropColumn(
                name: "ConfirmedAt",
                schema: "expenses",
                table: "settlement_payments");
        }
    }
}
