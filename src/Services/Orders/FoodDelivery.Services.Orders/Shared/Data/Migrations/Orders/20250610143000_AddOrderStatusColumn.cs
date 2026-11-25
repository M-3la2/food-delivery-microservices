using System;
using FoodDelivery.Services.Orders.Orders.Models;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodDelivery.Services.Orders.Shared.Data.Migrations.Orders
{
    /// <inheritdoc />
    public partial class AddOrderStatusColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "status",
                schema: "order",
                table: "orders",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                schema: "order",
                table: "orders",
                keyColumn: "id",
                keyValue: 1,
                column: "status",
                value: (int)OrderStatus.Created);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "status",
                schema: "order",
                table: "orders");
        }
    }
}