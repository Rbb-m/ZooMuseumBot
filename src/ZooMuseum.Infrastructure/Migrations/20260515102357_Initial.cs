using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZooMuseum.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "specimens",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    qr_token = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    latin_name = table.Column<string>(type: "text", nullable: false),
                    category = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    habitat = table.Column<string>(type: "text", nullable: false),
                    storage_location = table.Column<string>(type: "text", nullable: false),
                    is_on_display = table.Column<bool>(type: "boolean", nullable: false),
                    acquired_year = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_specimens", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_specimens_qr_token",
                table: "specimens",
                column: "qr_token",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "specimens");
        }
    }
}
