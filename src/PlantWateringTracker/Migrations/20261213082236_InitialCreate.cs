using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlantWateringTracker.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Plants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlantName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    RoomLocation = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    LastWatered = table.Column<DateTime>(type: "TEXT", nullable: false),
                    NeedsWater = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plants", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Plants");
        }
    }
}
