using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DbConcepts.Api.Migrations;

/// <inheritdoc />
public partial class _20261217140418_ConfigureProductCategoriesTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "Price",
            table: "Products",
            type: "numeric",
            nullable: false,
            defaultValue: 0m);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Price",
            table: "Products");
    }
}
