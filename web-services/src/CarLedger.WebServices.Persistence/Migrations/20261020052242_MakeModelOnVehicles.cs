using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarLedger.WebServices.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MakeModelOnVehicles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "make_id",
                schema: "core",
                table: "vehicles",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "model_id",
                schema: "core",
                table: "vehicles",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE core.vehicles AS v
                SET
                    model_id = t.model_id,
                    make_id = m.make_id
                FROM core.vehicle_trims AS t
                INNER JOIN core.vehicle_models AS m ON m.id = t.model_id
                WHERE v.trim_id = t.id
                  AND (v.model_id IS NULL OR v.make_id IS NULL);
                """);

            migrationBuilder.CreateIndex(
                name: "ix_vehicles_make_id",
                schema: "core",
                table: "vehicles",
                column: "make_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicles_model_id",
                schema: "core",
                table: "vehicles",
                column: "model_id");

            migrationBuilder.AddForeignKey(
                name: "fk_vehicles_vehicle_makes_make_id",
                schema: "core",
                table: "vehicles",
                column: "make_id",
                principalSchema: "core",
                principalTable: "vehicle_makes",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_vehicles_vehicle_models_model_id",
                schema: "core",
                table: "vehicles",
                column: "model_id",
                principalSchema: "core",
                principalTable: "vehicle_models",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_vehicles_vehicle_makes_make_id",
                schema: "core",
                table: "vehicles");

            migrationBuilder.DropForeignKey(
                name: "fk_vehicles_vehicle_models_model_id",
                schema: "core",
                table: "vehicles");

            migrationBuilder.DropIndex(
                name: "ix_vehicles_make_id",
                schema: "core",
                table: "vehicles");

            migrationBuilder.DropIndex(
                name: "ix_vehicles_model_id",
                schema: "core",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "make_id",
                schema: "core",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "model_id",
                schema: "core",
                table: "vehicles");
        }
    }
}
