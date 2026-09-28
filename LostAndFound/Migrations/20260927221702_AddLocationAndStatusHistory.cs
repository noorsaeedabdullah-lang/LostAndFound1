using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LostAndFound.Migrations
{
    /// <inheritdoc />
    public partial class AddLocationAndStatusHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StatusHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    StatusDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusHistories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LocationLostItem",
                columns: table => new
                {
                    LocationsId = table.Column<int>(type: "int", nullable: false),
                    LostItemsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationLostItem", x => new { x.LocationsId, x.LostItemsId });
                    table.ForeignKey(
                        name: "FK_LocationLostItem_Locations_LocationsId",
                        column: x => x.LocationsId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LocationLostItem_LostItems_LostItemsId",
                        column: x => x.LostItemsId,
                        principalTable: "LostItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LostItemStatusHistory",
                columns: table => new
                {
                    LostItemsId = table.Column<int>(type: "int", nullable: false),
                    StatusHistoriesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LostItemStatusHistory", x => new { x.LostItemsId, x.StatusHistoriesId });
                    table.ForeignKey(
                        name: "FK_LostItemStatusHistory_LostItems_LostItemsId",
                        column: x => x.LostItemsId,
                        principalTable: "LostItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LostItemStatusHistory_StatusHistories_StatusHistoriesId",
                        column: x => x.StatusHistoriesId,
                        principalTable: "StatusHistories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LocationLostItem_LostItemsId",
                table: "LocationLostItem",
                column: "LostItemsId");

            migrationBuilder.CreateIndex(
                name: "IX_LostItemStatusHistory_StatusHistoriesId",
                table: "LostItemStatusHistory",
                column: "StatusHistoriesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LocationLostItem");

            migrationBuilder.DropTable(
                name: "LostItemStatusHistory");

            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.DropTable(
                name: "StatusHistories");
        }
    }
}
