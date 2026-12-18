using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DbConcepts.Api.Migrations;

/// <inheritdoc />
public partial class _20261217183742_DataInsertedInTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_OrderItem_Orders_OrderId",
            table: "OrderItem");

        migrationBuilder.DropForeignKey(
            name: "FK_OrderItem_Products_ProductId",
            table: "OrderItem");

        migrationBuilder.DropPrimaryKey(
            name: "PK_OrderItem",
            table: "OrderItem");

        migrationBuilder.RenameTable(
            name: "OrderItem",
            newName: "OrdersItems");

        migrationBuilder.RenameIndex(
            name: "IX_OrderItem_ProductId",
            table: "OrdersItems",
            newName: "IX_OrdersItems_ProductId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_OrdersItems",
            table: "OrdersItems",
            columns: new[] { "OrderId", "ProductId" });

        migrationBuilder.AddForeignKey(
            name: "FK_OrdersItems_Orders_OrderId",
            table: "OrdersItems",
            column: "OrderId",
            principalTable: "Orders",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_OrdersItems_Products_ProductId",
            table: "OrdersItems",
            column: "ProductId",
            principalTable: "Products",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_OrdersItems_Orders_OrderId",
            table: "OrdersItems");

        migrationBuilder.DropForeignKey(
            name: "FK_OrdersItems_Products_ProductId",
            table: "OrdersItems");

        migrationBuilder.DropPrimaryKey(
            name: "PK_OrdersItems",
            table: "OrdersItems");

        migrationBuilder.RenameTable(
            name: "OrdersItems",
            newName: "OrderItem");

        migrationBuilder.RenameIndex(
            name: "IX_OrdersItems_ProductId",
            table: "OrderItem",
            newName: "IX_OrderItem_ProductId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_OrderItem",
            table: "OrderItem",
            columns: new[] { "OrderId", "ProductId" });

        migrationBuilder.AddForeignKey(
            name: "FK_OrderItem_Orders_OrderId",
            table: "OrderItem",
            column: "OrderId",
            principalTable: "Orders",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_OrderItem_Products_ProductId",
            table: "OrderItem",
            column: "ProductId",
            principalTable: "Products",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
