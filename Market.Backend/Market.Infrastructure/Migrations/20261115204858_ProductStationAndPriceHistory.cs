using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ProductStationAndPriceHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductPrices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValidFromUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChangedByUserId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductPrices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductPrices_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductPrices_Users_ChangedByUserId",
                        column: x => x.ChangedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrices_ChangedByUserId",
                table: "ProductPrices",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrices_ProductId_ValidFromUtc",
                table: "ProductPrices",
                columns: new[] { "ProductId", "ValidFromUtc" });

            migrationBuilder.Sql(@"
INSERT INTO ProductPrices (ProductId, Price, ValidFromUtc, ChangedByUserId, IsDeleted, CreatedAtUtc)
SELECT p.Id, p.Price, p.CreatedAtUtc, a.Id, 0, SYSUTCDATETIME()
FROM Products p
CROSS APPLY (SELECT TOP 1 u.Id FROM Users u WHERE u.IsAdmin = 1 ORDER BY u.Id) a;");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "StockQuantity",
                table: "Products");

            migrationBuilder.AddColumn<int>(
                name: "Station",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Products",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "StockQuantity",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"
UPDATE p SET p.Price = lp.Price
FROM Products p
CROSS APPLY (SELECT TOP 1 pp.Price FROM ProductPrices pp WHERE pp.ProductId = p.Id AND pp.ValidFromUtc <= SYSUTCDATETIME() ORDER BY pp.ValidFromUtc DESC, pp.Id DESC) lp;");

            migrationBuilder.DropColumn(
                name: "Station",
                table: "Products");

            migrationBuilder.DropTable(
                name: "ProductPrices");
        }
    }
}
