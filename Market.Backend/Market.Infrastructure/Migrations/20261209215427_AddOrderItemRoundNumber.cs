using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderItemRoundNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RoundNumber",
                table: "OrderItems",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(@"
UPDATE oi SET oi.RoundNumber = r.RoundNumber
FROM OrderItems oi
INNER JOIN (
    SELECT Id, DENSE_RANK() OVER (PARTITION BY OrderId ORDER BY SentAtUtc) AS RoundNumber
    FROM OrderItems
    WHERE SentAtUtc IS NOT NULL
) r ON r.Id = oi.Id;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RoundNumber",
                table: "OrderItems");
        }
    }
}
