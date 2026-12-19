using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarLedger.WebServices.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Phase1ExpansionB05ToB12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "has_gnv",
                schema: "core",
                table: "vehicles",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "previous_owners_count",
                schema: "core",
                table: "vehicles",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "transmission",
                schema: "core",
                table: "vehicles",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "schedule_id",
                schema: "core",
                table: "incomes",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_corrective",
                schema: "core",
                table: "expenses",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "policy_id",
                schema: "core",
                table: "expenses",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "imports",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_name = table.Column<string>(type: "character varying(260)", maxLength: 260, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    total_rows = table.Column<int>(type: "integer", nullable: false),
                    valid_rows = table.Column<int>(type: "integer", nullable: false),
                    invalid_rows = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_imports", x => x.id);
                    table.CheckConstraint("ck_imports_status", "status IN ('preview','confirmed','failed')");
                    table.ForeignKey(
                        name: "fk_imports_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalSchema: "core",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_imports_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "income_schedules",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    frequency = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    include_sundays = table.Column<bool>(type: "boolean", nullable: false),
                    starts_on = table.Column<DateOnly>(type: "date", nullable: false),
                    ends_on = table.Column<DateOnly>(type: "date", nullable: true),
                    last_generated_on = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_income_schedules", x => x.id);
                    table.CheckConstraint("ck_income_schedules_frequency", "frequency IN ('daily','weekly','monthly')");
                    table.CheckConstraint("ck_income_schedules_status", "status IN ('active','stopped')");
                    table.ForeignKey(
                        name: "fk_income_schedules_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalSchema: "core",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_income_schedules_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "insurance_policies",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurer_provider_id = table.Column<Guid>(type: "uuid", nullable: true),
                    policy_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    policy_number = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    coverage_notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    premium_total_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    premium_total_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    payment_mode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    installments_count = table.Column<int>(type: "integer", nullable: true),
                    installment_amount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    starts_on = table.Column<DateOnly>(type: "date", nullable: false),
                    ends_on = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_insurance_policies", x => x.id);
                    table.CheckConstraint("ck_insurance_policies_payment_mode", "payment_mode IN ('single','installments')");
                    table.CheckConstraint("ck_insurance_policies_policy_type", "policy_type IN ('soat','all_risk','civil_liability','life','other')");
                    table.CheckConstraint("ck_insurance_policies_status", "status IN ('active','expired','cancelled')");
                    table.ForeignKey(
                        name: "fk_insurance_policies_providers_insurer_provider_id",
                        column: x => x.insurer_provider_id,
                        principalSchema: "core",
                        principalTable: "providers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_insurance_policies_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalSchema: "core",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_insurance_policies_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "maintenance_plans",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_class_id = table.Column<Guid>(type: "uuid", nullable: false),
                    model_id = table.Column<Guid>(type: "uuid", nullable: true),
                    source = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_maintenance_plans", x => x.id);
                    table.ForeignKey(
                        name: "fk_maintenance_plans_vehicle_classes_vehicle_class_id",
                        column: x => x.vehicle_class_id,
                        principalSchema: "core",
                        principalTable: "vehicle_classes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_maintenance_plans_vehicle_models_model_id",
                        column: x => x.model_id,
                        principalSchema: "core",
                        principalTable: "vehicle_models",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_events",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    event_date = table.Column<DateOnly>(type: "date", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    odometer_km = table.Column<int>(type: "integer", nullable: true),
                    expense_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vehicle_events", x => x.id);
                    table.CheckConstraint("ck_vehicle_events_type", "type IN ('accident','inspection','modification','major_repair','ownership_change','other')");
                    table.ForeignKey(
                        name: "fk_vehicle_events_expenses_expense_id",
                        column: x => x.expense_id,
                        principalSchema: "core",
                        principalTable: "expenses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_vehicle_events_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalSchema: "core",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_vehicle_events_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "import_rows",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    import_id = table.Column<Guid>(type: "uuid", nullable: false),
                    row_number = table.Column<int>(type: "integer", nullable: false),
                    event_date = table.Column<DateOnly>(type: "date", nullable: true),
                    row_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    concept_code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    amount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    odometer_km = table.Column<int>(type: "integer", nullable: true),
                    gallons = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: true),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    provider_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    is_valid = table.Column<bool>(type: "boolean", nullable: false),
                    error_message = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_expense_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_fuel_log_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_income_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_import_rows", x => x.id);
                    table.ForeignKey(
                        name: "fk_import_rows_imports_import_id",
                        column: x => x.import_id,
                        principalSchema: "core",
                        principalTable: "imports",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "maintenance_plan_items",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    concept_code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    label = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    interval_km = table.Column<int>(type: "integer", nullable: true),
                    interval_months = table.Column<int>(type: "integer", nullable: true),
                    notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_maintenance_plan_items", x => x.id);
                    table.ForeignKey(
                        name: "fk_maintenance_plan_items_maintenance_plans_plan_id",
                        column: x => x.plan_id,
                        principalSchema: "core",
                        principalTable: "maintenance_plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_pending_items_plan_item_id",
                schema: "core",
                table: "pending_items",
                column: "plan_item_id");

            migrationBuilder.CreateIndex(
                name: "ix_incomes_schedule_id_event_date",
                schema: "core",
                table: "incomes",
                columns: new[] { "schedule_id", "event_date" },
                unique: true,
                filter: "schedule_id IS NOT NULL AND deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_expenses_policy_id",
                schema: "core",
                table: "expenses",
                column: "policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_import_rows_import_id_row_number",
                schema: "core",
                table: "import_rows",
                columns: new[] { "import_id", "row_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_imports_created_by_user_id",
                schema: "core",
                table: "imports",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_imports_vehicle_id_created_at",
                schema: "core",
                table: "imports",
                columns: new[] { "vehicle_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ix_income_schedules_created_by_user_id",
                schema: "core",
                table: "income_schedules",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_income_schedules_vehicle_id_status",
                schema: "core",
                table: "income_schedules",
                columns: new[] { "vehicle_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_insurance_policies_created_by_user_id",
                schema: "core",
                table: "insurance_policies",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_policies_insurer_provider_id",
                schema: "core",
                table: "insurance_policies",
                column: "insurer_provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_insurance_policies_vehicle_id_ends_on",
                schema: "core",
                table: "insurance_policies",
                columns: new[] { "vehicle_id", "ends_on" });

            migrationBuilder.CreateIndex(
                name: "ix_maintenance_plan_items_plan_id_concept_code",
                schema: "core",
                table: "maintenance_plan_items",
                columns: new[] { "plan_id", "concept_code" });

            migrationBuilder.CreateIndex(
                name: "ix_maintenance_plans_model_id",
                schema: "core",
                table: "maintenance_plans",
                column: "model_id");

            migrationBuilder.CreateIndex(
                name: "ix_maintenance_plans_vehicle_class_id_model_id_version",
                schema: "core",
                table: "maintenance_plans",
                columns: new[] { "vehicle_class_id", "model_id", "version" });

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_events_created_by_user_id",
                schema: "core",
                table: "vehicle_events",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_events_expense_id",
                schema: "core",
                table: "vehicle_events",
                column: "expense_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_events_vehicle_id_event_date",
                schema: "core",
                table: "vehicle_events",
                columns: new[] { "vehicle_id", "event_date" });

            migrationBuilder.AddForeignKey(
                name: "fk_expenses_insurance_policies_policy_id",
                schema: "core",
                table: "expenses",
                column: "policy_id",
                principalSchema: "core",
                principalTable: "insurance_policies",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_incomes_income_schedules_schedule_id",
                schema: "core",
                table: "incomes",
                column: "schedule_id",
                principalSchema: "core",
                principalTable: "income_schedules",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_pending_items_maintenance_plan_items_plan_item_id",
                schema: "core",
                table: "pending_items",
                column: "plan_item_id",
                principalSchema: "core",
                principalTable: "maintenance_plan_items",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            // B-04: normalize legacy fuel_type aliases to the design enum.
            migrationBuilder.Sql(
                """
                UPDATE core.fuel_logs
                SET fuel_type = 'regular'
                WHERE lower(fuel_type) IN ('corriente', 'gasolina');

                UPDATE core.fuel_logs
                SET fuel_type = 'gnv'
                WHERE lower(fuel_type) = 'gas';

                UPDATE core.fuel_logs
                SET price_per_gallon_amount = ROUND(
                        (SELECT e.amount FROM core.expenses e WHERE e.id = fuel_logs.expense_id AND e.deleted_at IS NULL) / NULLIF(gallons, 0),
                        2)
                WHERE (price_per_gallon_amount IS NULL OR price_per_gallon_amount = 0)
                  AND gallons > 0
                  AND deleted_at IS NULL;
                """);

            // B-03 leftover: drop renamed legacy tables after providers landed.
            migrationBuilder.Sql(
                """
                DROP TABLE IF EXISTS core.reminders_legacy;
                DROP TABLE IF EXISTS core.recurring_costs_legacy;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_expenses_insurance_policies_policy_id",
                schema: "core",
                table: "expenses");

            migrationBuilder.DropForeignKey(
                name: "fk_incomes_income_schedules_schedule_id",
                schema: "core",
                table: "incomes");

            migrationBuilder.DropForeignKey(
                name: "fk_pending_items_maintenance_plan_items_plan_item_id",
                schema: "core",
                table: "pending_items");

            migrationBuilder.DropTable(
                name: "import_rows",
                schema: "core");

            migrationBuilder.DropTable(
                name: "income_schedules",
                schema: "core");

            migrationBuilder.DropTable(
                name: "insurance_policies",
                schema: "core");

            migrationBuilder.DropTable(
                name: "maintenance_plan_items",
                schema: "core");

            migrationBuilder.DropTable(
                name: "vehicle_events",
                schema: "core");

            migrationBuilder.DropTable(
                name: "imports",
                schema: "core");

            migrationBuilder.DropTable(
                name: "maintenance_plans",
                schema: "core");

            migrationBuilder.DropIndex(
                name: "ix_pending_items_plan_item_id",
                schema: "core",
                table: "pending_items");

            migrationBuilder.DropIndex(
                name: "ix_incomes_schedule_id_event_date",
                schema: "core",
                table: "incomes");

            migrationBuilder.DropIndex(
                name: "ix_expenses_policy_id",
                schema: "core",
                table: "expenses");

            migrationBuilder.DropColumn(
                name: "has_gnv",
                schema: "core",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "previous_owners_count",
                schema: "core",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "transmission",
                schema: "core",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "schedule_id",
                schema: "core",
                table: "incomes");

            migrationBuilder.DropColumn(
                name: "is_corrective",
                schema: "core",
                table: "expenses");

            migrationBuilder.DropColumn(
                name: "policy_id",
                schema: "core",
                table: "expenses");
        }
    }
}
