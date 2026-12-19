using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarLedger.WebServices.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Phase1PlatformF101ToF107 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "consent_aggregate_at",
                schema: "core",
                table: "users",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "consent_version",
                schema: "core",
                table: "users",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "created_by_user_id",
                schema: "core",
                table: "incomes",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "created_by_user_id",
                schema: "core",
                table: "fuel_logs",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "station_provider_id",
                schema: "core",
                table: "fuel_logs",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "created_by_user_id",
                schema: "core",
                table: "expenses",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "provider_id",
                schema: "core",
                table: "expenses",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "rating",
                schema: "core",
                table: "expenses",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "rating_note",
                schema: "core",
                table: "expenses",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "fleets",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fleets", x => x.id);
                    table.ForeignKey(
                        name: "fk_fleets_users_owner_user_id",
                        column: x => x.owner_user_id,
                        principalSchema: "core",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "providers",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    normalized_name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    city_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    merged_into_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_providers", x => x.id);
                    table.CheckConstraint("ck_providers_status", "status IN ('active','merged')");
                    table.CheckConstraint("ck_providers_type", "type IN ('workshop','fuel_station','car_wash','tow','insurer','tramitador','parts_store','other')");
                    table.ForeignKey(
                        name: "fk_providers_cities_city_id",
                        column: x => x.city_id,
                        principalSchema: "core",
                        principalTable: "cities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_providers_providers_merged_into_id",
                        column: x => x.merged_into_id,
                        principalSchema: "core",
                        principalTable: "providers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_providers_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalSchema: "core",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_members",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    invite_token_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    invite_expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    invited_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    accepted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vehicle_members", x => x.id);
                    table.CheckConstraint("ck_vehicle_members_role", "role IN ('owner','admin','collaborator','viewer')");
                    table.CheckConstraint("ck_vehicle_members_status", "status IN ('pending','active','revoked')");
                    table.ForeignKey(
                        name: "fk_vehicle_members_users_invited_by_user_id",
                        column: x => x.invited_by_user_id,
                        principalSchema: "core",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_vehicle_members_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "core",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_vehicle_members_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "fleet_vehicles",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    fleet_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fleet_vehicles", x => x.id);
                    table.ForeignKey(
                        name: "fk_fleet_vehicles_fleets_fleet_id",
                        column: x => x.fleet_id,
                        principalSchema: "core",
                        principalTable: "fleets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_fleet_vehicles_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_incomes_created_by_user_id",
                schema: "core",
                table: "incomes",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_fuel_logs_created_by_user_id",
                schema: "core",
                table: "fuel_logs",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_fuel_logs_station_provider_id",
                schema: "core",
                table: "fuel_logs",
                column: "station_provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_expenses_created_by_user_id",
                schema: "core",
                table: "expenses",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_expenses_provider_id",
                schema: "core",
                table: "expenses",
                column: "provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_fleet_vehicles_fleet_id_vehicle_id",
                schema: "core",
                table: "fleet_vehicles",
                columns: new[] { "fleet_id", "vehicle_id" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_fleet_vehicles_vehicle_id",
                schema: "core",
                table: "fleet_vehicles",
                column: "vehicle_id");

            migrationBuilder.CreateIndex(
                name: "ix_fleets_owner_user_id_name",
                schema: "core",
                table: "fleets",
                columns: new[] { "owner_user_id", "name" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_providers_city_id",
                schema: "core",
                table: "providers",
                column: "city_id");

            migrationBuilder.CreateIndex(
                name: "ix_providers_created_by_user_id",
                schema: "core",
                table: "providers",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_providers_merged_into_id",
                schema: "core",
                table: "providers",
                column: "merged_into_id");

            migrationBuilder.CreateIndex(
                name: "ix_providers_type_normalized_name_city_id",
                schema: "core",
                table: "providers",
                columns: new[] { "type", "normalized_name", "city_id" },
                unique: true,
                filter: "deleted_at IS NULL AND status = 'active'");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_members_invite_token_hash",
                schema: "core",
                table: "vehicle_members",
                column: "invite_token_hash",
                unique: true,
                filter: "invite_token_hash IS NOT NULL AND deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_members_invited_by_user_id",
                schema: "core",
                table: "vehicle_members",
                column: "invited_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_members_user_id",
                schema: "core",
                table: "vehicle_members",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_members_vehicle_id_status",
                schema: "core",
                table: "vehicle_members",
                columns: new[] { "vehicle_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_members_vehicle_id_user_id",
                schema: "core",
                table: "vehicle_members",
                columns: new[] { "vehicle_id", "user_id" },
                unique: true,
                filter: "user_id IS NOT NULL AND status = 'active' AND deleted_at IS NULL");

            migrationBuilder.AddForeignKey(
                name: "fk_expenses_providers_provider_id",
                schema: "core",
                table: "expenses",
                column: "provider_id",
                principalSchema: "core",
                principalTable: "providers",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_expenses_users_created_by_user_id",
                schema: "core",
                table: "expenses",
                column: "created_by_user_id",
                principalSchema: "core",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_fuel_logs_providers_station_provider_id",
                schema: "core",
                table: "fuel_logs",
                column: "station_provider_id",
                principalSchema: "core",
                principalTable: "providers",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_fuel_logs_users_created_by_user_id",
                schema: "core",
                table: "fuel_logs",
                column: "created_by_user_id",
                principalSchema: "core",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_incomes_users_created_by_user_id",
                schema: "core",
                table: "incomes",
                column: "created_by_user_id",
                principalSchema: "core",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_expenses_providers_provider_id",
                schema: "core",
                table: "expenses");

            migrationBuilder.DropForeignKey(
                name: "fk_expenses_users_created_by_user_id",
                schema: "core",
                table: "expenses");

            migrationBuilder.DropForeignKey(
                name: "fk_fuel_logs_providers_station_provider_id",
                schema: "core",
                table: "fuel_logs");

            migrationBuilder.DropForeignKey(
                name: "fk_fuel_logs_users_created_by_user_id",
                schema: "core",
                table: "fuel_logs");

            migrationBuilder.DropForeignKey(
                name: "fk_incomes_users_created_by_user_id",
                schema: "core",
                table: "incomes");

            migrationBuilder.DropTable(
                name: "fleet_vehicles",
                schema: "core");

            migrationBuilder.DropTable(
                name: "providers",
                schema: "core");

            migrationBuilder.DropTable(
                name: "vehicle_members",
                schema: "core");

            migrationBuilder.DropTable(
                name: "fleets",
                schema: "core");

            migrationBuilder.DropIndex(
                name: "ix_incomes_created_by_user_id",
                schema: "core",
                table: "incomes");

            migrationBuilder.DropIndex(
                name: "ix_fuel_logs_created_by_user_id",
                schema: "core",
                table: "fuel_logs");

            migrationBuilder.DropIndex(
                name: "ix_fuel_logs_station_provider_id",
                schema: "core",
                table: "fuel_logs");

            migrationBuilder.DropIndex(
                name: "ix_expenses_created_by_user_id",
                schema: "core",
                table: "expenses");

            migrationBuilder.DropIndex(
                name: "ix_expenses_provider_id",
                schema: "core",
                table: "expenses");

            migrationBuilder.DropColumn(
                name: "consent_aggregate_at",
                schema: "core",
                table: "users");

            migrationBuilder.DropColumn(
                name: "consent_version",
                schema: "core",
                table: "users");

            migrationBuilder.DropColumn(
                name: "created_by_user_id",
                schema: "core",
                table: "incomes");

            migrationBuilder.DropColumn(
                name: "created_by_user_id",
                schema: "core",
                table: "fuel_logs");

            migrationBuilder.DropColumn(
                name: "station_provider_id",
                schema: "core",
                table: "fuel_logs");

            migrationBuilder.DropColumn(
                name: "created_by_user_id",
                schema: "core",
                table: "expenses");

            migrationBuilder.DropColumn(
                name: "provider_id",
                schema: "core",
                table: "expenses");

            migrationBuilder.DropColumn(
                name: "rating",
                schema: "core",
                table: "expenses");

            migrationBuilder.DropColumn(
                name: "rating_note",
                schema: "core",
                table: "expenses");
        }
    }
}
