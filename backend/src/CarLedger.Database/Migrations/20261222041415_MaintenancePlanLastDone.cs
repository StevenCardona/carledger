using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarLedger.Database.Migrations
{
    /// <inheritdoc />
    public partial class MaintenancePlanLastDone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "last_done_date",
                table: "maintenance_plan_items",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "last_done_km",
                table: "maintenance_plan_items",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "last_done_date",
                table: "maintenance_plan_items");

            migrationBuilder.DropColumn(
                name: "last_done_km",
                table: "maintenance_plan_items");
        }
    }
}
