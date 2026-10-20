using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarLedger.WebServices.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CoreDomainSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "core");

            migrationBuilder.CreateTable(
                name: "departments",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_departments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "expense_categories",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    group = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_expense_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_classes",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    group = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vehicle_classes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_makes",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vehicle_makes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_service_types",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vehicle_service_types", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cities",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dane_code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cities", x => x.id);
                    table.ForeignKey(
                        name: "fk_cities_departments_department_id",
                        column: x => x.department_id,
                        principalSchema: "core",
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_models",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    make_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vehicle_models", x => x.id);
                    table.ForeignKey(
                        name: "fk_vehicle_models_vehicle_makes_make_id",
                        column: x => x.make_id,
                        principalSchema: "core",
                        principalTable: "vehicle_makes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "regulatory_rules",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    rule_type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    city_id = table.Column<Guid>(type: "uuid", nullable: true),
                    department_id = table.Column<Guid>(type: "uuid", nullable: true),
                    vehicle_class_id = table.Column<Guid>(type: "uuid", nullable: true),
                    service_type_id = table.Column<Guid>(type: "uuid", nullable: true),
                    parameters_json = table.Column<string>(type: "jsonb", nullable: false),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: false),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    source_url = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    source_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    approved_by = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    approved_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_regulatory_rules", x => x.id);
                    table.ForeignKey(
                        name: "fk_regulatory_rules_cities_city_id",
                        column: x => x.city_id,
                        principalSchema: "core",
                        principalTable: "cities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_regulatory_rules_departments_department_id",
                        column: x => x.department_id,
                        principalSchema: "core",
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_regulatory_rules_vehicle_classes_vehicle_class_id",
                        column: x => x.vehicle_class_id,
                        principalSchema: "core",
                        principalTable: "vehicle_classes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_regulatory_rules_vehicle_service_types_service_type_id",
                        column: x => x.service_type_id,
                        principalSchema: "core",
                        principalTable: "vehicle_service_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "users",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    clerk_user_id = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    display_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: true),
                    phone = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    country_code = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    city_id = table.Column<Guid>(type: "uuid", nullable: true),
                    data_consent_granted = table.Column<bool>(type: "boolean", nullable: false),
                    data_consent_granted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                    table.ForeignKey(
                        name: "fk_users_cities_city_id",
                        column: x => x.city_id,
                        principalSchema: "core",
                        principalTable: "cities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_trims",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    model_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    production_start_year = table.Column<int>(type: "integer", nullable: true),
                    production_end_year = table.Column<int>(type: "integer", nullable: true),
                    engine = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    displacement_cc = table.Column<int>(type: "integer", nullable: true),
                    fuel_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    transmission = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    official_consumption_km_per_gallon = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vehicle_trims", x => x.id);
                    table.ForeignKey(
                        name: "fk_vehicle_trims_vehicle_models_model_id",
                        column: x => x.model_id,
                        principalSchema: "core",
                        principalTable: "vehicle_models",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "vehicles",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    trim_id = table.Column<Guid>(type: "uuid", nullable: true),
                    vehicle_class_id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    plate = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    vin = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    engine_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    chassis_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    model_year = table.Column<int>(type: "integer", nullable: false),
                    color = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    displacement_cc = table.Column<int>(type: "integer", nullable: true),
                    fuel_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    capacity = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    registration_city_id = table.Column<Guid>(type: "uuid", nullable: true),
                    registration_date = table.Column<DateOnly>(type: "date", nullable: true),
                    current_odometer = table.Column<int>(type: "integer", nullable: false),
                    purchase_date = table.Column<DateOnly>(type: "date", nullable: true),
                    purchase_price_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    purchase_price_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    verification_status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vehicles", x => x.id);
                    table.ForeignKey(
                        name: "fk_vehicles_cities_registration_city_id",
                        column: x => x.registration_city_id,
                        principalSchema: "core",
                        principalTable: "cities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_vehicles_vehicle_classes_vehicle_class_id",
                        column: x => x.vehicle_class_id,
                        principalSchema: "core",
                        principalTable: "vehicle_classes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_vehicles_vehicle_service_types_service_type_id",
                        column: x => x.service_type_id,
                        principalSchema: "core",
                        principalTable: "vehicle_service_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_vehicles_vehicle_trims_trim_id",
                        column: x => x.trim_id,
                        principalSchema: "core",
                        principalTable: "vehicle_trims",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "attachments",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    attachment_type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    storage_key = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    content_type = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    size_bytes = table.Column<long>(type: "bigint", nullable: true),
                    related_entity_type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    related_entity_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_attachments", x => x.id);
                    table.ForeignKey(
                        name: "fk_attachments_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "recurring_costs",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    estimated_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    due_date = table.Column<DateOnly>(type: "date", nullable: false),
                    frequency = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_recurring_costs", x => x.id);
                    table.ForeignKey(
                        name: "fk_recurring_costs_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "reminders",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reminder_type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    due_date = table.Column<DateOnly>(type: "date", nullable: true),
                    due_odometer = table.Column<int>(type: "integer", nullable: true),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    channel = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reminders", x => x.id);
                    table.ForeignKey(
                        name: "fk_reminders_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_activities",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    activity_type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    platform_or_client = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    started_on = table.Column<DateOnly>(type: "date", nullable: false),
                    ended_on = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vehicle_activities", x => x.id);
                    table.ForeignKey(
                        name: "fk_vehicle_activities_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_field_changes",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    field_name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    old_value = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    new_value = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    changed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vehicle_field_changes", x => x.id);
                    table.ForeignKey(
                        name: "fk_vehicle_field_changes_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "core",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_vehicle_field_changes_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_ownerships",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    started_on = table.Column<DateOnly>(type: "date", nullable: false),
                    ended_on = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vehicle_ownerships", x => x.id);
                    table.ForeignKey(
                        name: "fk_vehicle_ownerships_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "core",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_vehicle_ownerships_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "expenses",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    provider_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    payment_method = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    attachment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    event_date = table.Column<DateOnly>(type: "date", nullable: false),
                    odometer = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_expenses", x => x.id);
                    table.ForeignKey(
                        name: "fk_expenses_attachments_attachment_id",
                        column: x => x.attachment_id,
                        principalSchema: "core",
                        principalTable: "attachments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_expenses_expense_categories_category_id",
                        column: x => x.category_id,
                        principalSchema: "core",
                        principalTable: "expense_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_expenses_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "incomes",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    activity_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    event_date = table.Column<DateOnly>(type: "date", nullable: false),
                    odometer = table.Column<int>(type: "integer", nullable: true),
                    period = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_incomes", x => x.id);
                    table.ForeignKey(
                        name: "fk_incomes_vehicle_activities_activity_id",
                        column: x => x.activity_id,
                        principalSchema: "core",
                        principalTable: "vehicle_activities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_incomes_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "fuel_logs",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    expense_id = table.Column<Guid>(type: "uuid", nullable: false),
                    gallons = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                    price_per_gallon_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    price_per_gallon_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    is_full_tank = table.Column<bool>(type: "boolean", nullable: false),
                    fuel_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    event_date = table.Column<DateOnly>(type: "date", nullable: false),
                    odometer = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fuel_logs", x => x.id);
                    table.ForeignKey(
                        name: "fk_fuel_logs_expenses_expense_id",
                        column: x => x.expense_id,
                        principalSchema: "core",
                        principalTable: "expenses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_fuel_logs_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "maintenance_records",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    expense_id = table.Column<Guid>(type: "uuid", nullable: false),
                    maintenance_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    workshop_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_maintenance_records", x => x.id);
                    table.ForeignKey(
                        name: "fk_maintenance_records_expenses_expense_id",
                        column: x => x.expense_id,
                        principalSchema: "core",
                        principalTable: "expenses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "maintenance_items",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    maintenance_record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    item_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    quantity = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                    unit_price_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    unit_price_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_maintenance_items", x => x.id);
                    table.ForeignKey(
                        name: "fk_maintenance_items_maintenance_records_maintenance_record_id",
                        column: x => x.maintenance_record_id,
                        principalSchema: "core",
                        principalTable: "maintenance_records",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_attachments_vehicle_id",
                schema: "core",
                table: "attachments",
                column: "vehicle_id");

            migrationBuilder.CreateIndex(
                name: "ix_cities_dane_code",
                schema: "core",
                table: "cities",
                column: "dane_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cities_department_id",
                schema: "core",
                table: "cities",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_departments_code",
                schema: "core",
                table: "departments",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_expense_categories_code",
                schema: "core",
                table: "expense_categories",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_expenses_attachment_id",
                schema: "core",
                table: "expenses",
                column: "attachment_id");

            migrationBuilder.CreateIndex(
                name: "ix_expenses_category_id",
                schema: "core",
                table: "expenses",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ix_expenses_vehicle_id_event_date",
                schema: "core",
                table: "expenses",
                columns: new[] { "vehicle_id", "event_date" });

            migrationBuilder.CreateIndex(
                name: "ix_fuel_logs_expense_id",
                schema: "core",
                table: "fuel_logs",
                column: "expense_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fuel_logs_vehicle_id_event_date",
                schema: "core",
                table: "fuel_logs",
                columns: new[] { "vehicle_id", "event_date" });

            migrationBuilder.CreateIndex(
                name: "ix_incomes_activity_id",
                schema: "core",
                table: "incomes",
                column: "activity_id");

            migrationBuilder.CreateIndex(
                name: "ix_incomes_vehicle_id_event_date",
                schema: "core",
                table: "incomes",
                columns: new[] { "vehicle_id", "event_date" });

            migrationBuilder.CreateIndex(
                name: "ix_maintenance_items_maintenance_record_id",
                schema: "core",
                table: "maintenance_items",
                column: "maintenance_record_id");

            migrationBuilder.CreateIndex(
                name: "ix_maintenance_records_expense_id",
                schema: "core",
                table: "maintenance_records",
                column: "expense_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_recurring_costs_vehicle_id",
                schema: "core",
                table: "recurring_costs",
                column: "vehicle_id");

            migrationBuilder.CreateIndex(
                name: "ix_regulatory_rules_city_id",
                schema: "core",
                table: "regulatory_rules",
                column: "city_id");

            migrationBuilder.CreateIndex(
                name: "ix_regulatory_rules_department_id",
                schema: "core",
                table: "regulatory_rules",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_regulatory_rules_service_type_id",
                schema: "core",
                table: "regulatory_rules",
                column: "service_type_id");

            migrationBuilder.CreateIndex(
                name: "ix_regulatory_rules_vehicle_class_id",
                schema: "core",
                table: "regulatory_rules",
                column: "vehicle_class_id");

            migrationBuilder.CreateIndex(
                name: "ix_reminders_vehicle_id",
                schema: "core",
                table: "reminders",
                column: "vehicle_id");

            migrationBuilder.CreateIndex(
                name: "ix_users_city_id",
                schema: "core",
                table: "users",
                column: "city_id");

            migrationBuilder.CreateIndex(
                name: "ix_users_clerk_user_id",
                schema: "core",
                table: "users",
                column: "clerk_user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_activities_vehicle_id",
                schema: "core",
                table: "vehicle_activities",
                column: "vehicle_id",
                unique: true,
                filter: "ended_on IS NULL AND deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_classes_code",
                schema: "core",
                table: "vehicle_classes",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_field_changes_user_id",
                schema: "core",
                table: "vehicle_field_changes",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_field_changes_vehicle_id_changed_at",
                schema: "core",
                table: "vehicle_field_changes",
                columns: new[] { "vehicle_id", "changed_at" });

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_makes_code",
                schema: "core",
                table: "vehicle_makes",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_models_make_id_code",
                schema: "core",
                table: "vehicle_models",
                columns: new[] { "make_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_ownerships_user_id",
                schema: "core",
                table: "vehicle_ownerships",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_ownerships_vehicle_id",
                schema: "core",
                table: "vehicle_ownerships",
                column: "vehicle_id",
                unique: true,
                filter: "ended_on IS NULL AND deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_service_types_code",
                schema: "core",
                table: "vehicle_service_types",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_trims_model_id_code",
                schema: "core",
                table: "vehicle_trims",
                columns: new[] { "model_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_vehicles_plate",
                schema: "core",
                table: "vehicles",
                column: "plate",
                unique: true,
                filter: "deleted_at IS NULL AND status = 'active'");

            migrationBuilder.CreateIndex(
                name: "ix_vehicles_registration_city_id",
                schema: "core",
                table: "vehicles",
                column: "registration_city_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicles_service_type_id",
                schema: "core",
                table: "vehicles",
                column: "service_type_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicles_trim_id",
                schema: "core",
                table: "vehicles",
                column: "trim_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicles_vehicle_class_id",
                schema: "core",
                table: "vehicles",
                column: "vehicle_class_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fuel_logs",
                schema: "core");

            migrationBuilder.DropTable(
                name: "incomes",
                schema: "core");

            migrationBuilder.DropTable(
                name: "maintenance_items",
                schema: "core");

            migrationBuilder.DropTable(
                name: "recurring_costs",
                schema: "core");

            migrationBuilder.DropTable(
                name: "regulatory_rules",
                schema: "core");

            migrationBuilder.DropTable(
                name: "reminders",
                schema: "core");

            migrationBuilder.DropTable(
                name: "vehicle_field_changes",
                schema: "core");

            migrationBuilder.DropTable(
                name: "vehicle_ownerships",
                schema: "core");

            migrationBuilder.DropTable(
                name: "vehicle_activities",
                schema: "core");

            migrationBuilder.DropTable(
                name: "maintenance_records",
                schema: "core");

            migrationBuilder.DropTable(
                name: "users",
                schema: "core");

            migrationBuilder.DropTable(
                name: "expenses",
                schema: "core");

            migrationBuilder.DropTable(
                name: "attachments",
                schema: "core");

            migrationBuilder.DropTable(
                name: "expense_categories",
                schema: "core");

            migrationBuilder.DropTable(
                name: "vehicles",
                schema: "core");

            migrationBuilder.DropTable(
                name: "cities",
                schema: "core");

            migrationBuilder.DropTable(
                name: "vehicle_classes",
                schema: "core");

            migrationBuilder.DropTable(
                name: "vehicle_service_types",
                schema: "core");

            migrationBuilder.DropTable(
                name: "vehicle_trims",
                schema: "core");

            migrationBuilder.DropTable(
                name: "departments",
                schema: "core");

            migrationBuilder.DropTable(
                name: "vehicle_models",
                schema: "core");

            migrationBuilder.DropTable(
                name: "vehicle_makes",
                schema: "core");
        }
    }
}
