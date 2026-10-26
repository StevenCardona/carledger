using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarLedger.WebServices.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Phase1Nucleus : Migration
    {
        private static readonly Guid CategoryFuel = Guid.Parse("44444444-4444-4444-4444-444444444002");
        private static readonly Guid CategoryMaintenance = Guid.Parse("44444444-4444-4444-4444-444444444001");
        private static readonly Guid CategoryDocuments = Guid.Parse("44444444-4444-4444-4444-444444444006");
        private static readonly Guid CategoryOther = Guid.Parse("44444444-4444-4444-4444-444444444005");

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "custom_make",
                schema: "core",
                table: "vehicles",
                type: "character varying(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "custom_model",
                schema: "core",
                table: "vehicles",
                type: "character varying(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "profile_card_dismissed_at",
                schema: "core",
                table: "vehicles",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "removal_reason",
                schema: "core",
                table: "vehicles",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "period",
                schema: "core",
                table: "incomes",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32);

            migrationBuilder.AlterColumn<Guid>(
                name: "activity_id",
                schema: "core",
                table: "incomes",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<string>(
                name: "concept_code",
                schema: "core",
                table: "expenses",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                schema: "core",
                table: "expense_categories",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateTable(
                name: "pending_items",
                schema: "core",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    concept_code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    title = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    due_date = table.Column<DateOnly>(type: "date", nullable: true),
                    due_odometer_km = table.Column<int>(type: "integer", nullable: true),
                    repeat_every_months = table.Column<int>(type: "integer", nullable: true),
                    repeat_every_km = table.Column<int>(type: "integer", nullable: true),
                    estimated_amount = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: true),
                    notify_days_before = table.Column<int>(type: "integer", nullable: false, defaultValue: 30),
                    notify_km_before = table.Column<int>(type: "integer", nullable: false, defaultValue: 500),
                    notes = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    completed_expense_id = table.Column<Guid>(type: "uuid", nullable: true),
                    plan_item_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pending_items", x => x.id);
                    table.CheckConstraint("ck_pending_items_concept_code", "concept_code IN ('oil_change','maintenance_general','soat','tecnomecanica','vehicle_tax','insurance','other')");
                    table.CheckConstraint("ck_pending_items_due", "due_date IS NOT NULL OR due_odometer_km IS NOT NULL");
                    table.CheckConstraint("ck_pending_items_other_title", "concept_code <> 'other' OR (title IS NOT NULL AND length(btrim(title)) > 0)");
                    table.CheckConstraint("ck_pending_items_status", "status IN ('pending','done')");
                    table.ForeignKey(
                        name: "fk_pending_items_expenses_completed_expense_id",
                        column: x => x.completed_expense_id,
                        principalSchema: "core",
                        principalTable: "expenses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_pending_items_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalSchema: "core",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pending_items_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "core",
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            // Every vehicle needs catalog make+model or a custom make+model before the check applies.
            migrationBuilder.Sql("""
                UPDATE core.vehicles v
                SET model_id = t.model_id,
                    make_id = coalesce(v.make_id, md.make_id)
                FROM core.vehicle_trims t
                JOIN core.vehicle_models md ON md.id = t.model_id
                WHERE v.trim_id = t.id AND (v.make_id IS NULL OR v.model_id IS NULL);

                UPDATE core.vehicles
                SET custom_make = coalesce(custom_make, 'Sin especificar'),
                    custom_model = coalesce(custom_model, 'Sin especificar')
                WHERE NOT ((make_id IS NOT NULL AND model_id IS NOT NULL)
                        OR (custom_make IS NOT NULL AND custom_model IS NOT NULL));
                """);
            migrationBuilder.AddCheckConstraint(
                name: "ck_vehicles_make_model_or_custom",
                schema: "core",
                table: "vehicles",
                sql: "(make_id IS NOT NULL AND model_id IS NOT NULL) OR (custom_make IS NOT NULL AND custom_model IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "ix_expenses_vehicle_id_concept_code",
                schema: "core",
                table: "expenses",
                columns: new[] { "vehicle_id", "concept_code" });

            migrationBuilder.AddCheckConstraint(
                name: "ck_expenses_concept_code",
                schema: "core",
                table: "expenses",
                sql: "concept_code IS NULL OR concept_code IN ('oil_change','maintenance_general','soat','tecnomecanica','vehicle_tax','insurance','other')");

            migrationBuilder.CreateIndex(
                name: "ix_pending_items_completed_expense_id",
                schema: "core",
                table: "pending_items",
                column: "completed_expense_id");

            migrationBuilder.CreateIndex(
                name: "ix_pending_items_created_by_user_id",
                schema: "core",
                table: "pending_items",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_pending_items_vehicle_id_due_date",
                schema: "core",
                table: "pending_items",
                columns: new[] { "vehicle_id", "due_date" });

            migrationBuilder.CreateIndex(
                name: "ix_pending_items_vehicle_id_due_odometer_km",
                schema: "core",
                table: "pending_items",
                columns: new[] { "vehicle_id", "due_odometer_km" });

            migrationBuilder.CreateIndex(
                name: "ix_pending_items_vehicle_id_status",
                schema: "core",
                table: "pending_items",
                columns: new[] { "vehicle_id", "status" });

            // --- Data: four active categories; remapped expenses; concept_code; pending_items ---
            migrationBuilder.Sql($"""
                -- Ensure the four active categories exist (fixed ids when free; else keep existing rows).
                INSERT INTO core.expense_categories (id, code, name, "group", is_active, created_at, updated_at, deleted_at)
                SELECT v.id, v.code, v.name, v.grp, TRUE, NOW(), NOW(), NULL
                FROM (VALUES
                  ('{CategoryFuel}'::uuid, 'fuel', 'Combustible', 'operational'),
                  ('{CategoryMaintenance}'::uuid, 'maintenance', 'Mantenimiento', 'operational'),
                  ('{CategoryDocuments}'::uuid, 'documents', 'Documentos e impuestos', 'regulatory'),
                  ('{CategoryOther}'::uuid, 'other', 'Otros', 'other')
                ) AS v(id, code, name, grp)
                WHERE NOT EXISTS (
                  SELECT 1 FROM core.expense_categories c WHERE c.code = v.code AND c.deleted_at IS NULL)
                  AND NOT EXISTS (
                  SELECT 1 FROM core.expense_categories c WHERE c.id = v.id);

                UPDATE core.expense_categories
                SET name = CASE code
                      WHEN 'fuel' THEN 'Combustible'
                      WHEN 'maintenance' THEN 'Mantenimiento'
                      WHEN 'documents' THEN 'Documentos e impuestos'
                      WHEN 'other' THEN 'Otros'
                      ELSE name END,
                    is_active = TRUE,
                    updated_at = NOW(),
                    deleted_at = NULL
                WHERE code IN ('fuel', 'maintenance', 'documents', 'other');

                UPDATE core.expense_categories
                SET is_active = FALSE, updated_at = NOW()
                WHERE code NOT IN ('fuel', 'maintenance', 'documents', 'other')
                  AND deleted_at IS NULL;

                -- Remap category_id (totals unchanged: only FK target changes)
                UPDATE core.expenses e
                SET category_id = target.id,
                    updated_at = NOW()
                FROM core.expense_categories old_cat
                CROSS JOIN LATERAL (
                  SELECT c.id
                  FROM core.expense_categories c
                  WHERE c.deleted_at IS NULL
                    AND c.code = CASE
                      WHEN old_cat.code IN ('fuel') THEN 'fuel'
                      WHEN old_cat.code IN ('maintenance') THEN 'maintenance'
                      WHEN old_cat.code IN ('documents', 'annual', 'ownership') THEN 'documents'
                      ELSE 'other'
                    END
                  ORDER BY c.is_active DESC, c.created_at
                  LIMIT 1
                ) AS target
                WHERE e.category_id = old_cat.id
                  AND e.deleted_at IS NULL
                  AND old_cat.code NOT IN ('fuel', 'maintenance', 'documents', 'other');

                -- concept_code from description keywords + category (design UX-02)
                UPDATE core.expenses e
                SET concept_code = CASE
                    WHEN c.code = 'fuel' THEN NULL
                    WHEN lower(coalesce(e.description, '')) LIKE '%aceite%' THEN 'oil_change'
                    WHEN lower(coalesce(e.description, '')) LIKE '%soat%' THEN 'soat'
                    WHEN lower(coalesce(e.description, '')) LIKE '%tecno%' THEN 'tecnomecanica'
                    WHEN lower(coalesce(e.description, '')) LIKE '%impuesto%' THEN 'vehicle_tax'
                    WHEN lower(coalesce(e.description, '')) LIKE '%seguro%' THEN 'insurance'
                    WHEN c.code = 'maintenance' THEN 'maintenance_general'
                    WHEN c.code = 'other' THEN 'other'
                    ELSE NULL
                  END,
                    updated_at = NOW()
                FROM core.expense_categories c
                WHERE e.category_id = c.id
                  AND e.deleted_at IS NULL
                  AND e.concept_code IS NULL;

                -- reminders → pending_items
                INSERT INTO core.pending_items (
                  id, vehicle_id, concept_code, title, due_date, due_odometer_km,
                  repeat_every_months, repeat_every_km, estimated_amount,
                  notify_days_before, notify_km_before, notes, status,
                  completed_at, completed_expense_id, plan_item_id, created_by_user_id,
                  created_at, updated_at, deleted_at)
                SELECT
                  r.id,
                  r.vehicle_id,
                  CASE
                    WHEN lower(r.reminder_type) LIKE '%soat%' THEN 'soat'
                    WHEN lower(r.reminder_type) LIKE '%tecno%' THEN 'tecnomecanica'
                    WHEN lower(r.reminder_type) LIKE '%impuesto%' OR lower(r.reminder_type) LIKE '%tax%' THEN 'vehicle_tax'
                    WHEN lower(r.reminder_type) LIKE '%seguro%' OR lower(r.reminder_type) LIKE '%insurance%' THEN 'insurance'
                    WHEN lower(r.reminder_type) LIKE '%aceite%' OR lower(r.reminder_type) LIKE '%oil%' THEN 'oil_change'
                    WHEN lower(r.reminder_type) LIKE '%manten%' OR lower(r.reminder_type) LIKE '%repair%' THEN 'maintenance_general'
                    ELSE 'other'
                  END,
                  CASE
                    WHEN lower(r.reminder_type) LIKE '%soat%'
                      OR lower(r.reminder_type) LIKE '%tecno%'
                      OR lower(r.reminder_type) LIKE '%impuesto%'
                      OR lower(r.reminder_type) LIKE '%tax%'
                      OR lower(r.reminder_type) LIKE '%seguro%'
                      OR lower(r.reminder_type) LIKE '%insurance%'
                      OR lower(r.reminder_type) LIKE '%aceite%'
                      OR lower(r.reminder_type) LIKE '%oil%'
                      OR lower(r.reminder_type) LIKE '%manten%'
                      OR lower(r.reminder_type) LIKE '%repair%'
                    THEN NULL
                    ELSE left(coalesce(nullif(btrim(r.reminder_type), ''), 'Pendiente'), 80)
                  END,
                  r.due_date,
                  r.due_odometer,
                  NULL,
                  NULL,
                  NULL,
                  30,
                  500,
                  r.notes,
                  CASE WHEN lower(r.status) IN ('done', 'completed', 'cancelled') THEN 'done' ELSE 'pending' END,
                  CASE WHEN lower(r.status) IN ('done', 'completed', 'cancelled') THEN r.updated_at ELSE NULL END,
                  NULL,
                  NULL,
                  coalesce(
                    (SELECT o.user_id FROM core.vehicle_ownerships o
                     WHERE o.vehicle_id = r.vehicle_id AND o.deleted_at IS NULL AND o.ended_on IS NULL
                     ORDER BY o.started_on DESC LIMIT 1),
                    (SELECT o.user_id FROM core.vehicle_ownerships o
                     WHERE o.vehicle_id = r.vehicle_id AND o.deleted_at IS NULL
                     ORDER BY o.started_on DESC LIMIT 1),
                    (SELECT u.id FROM core.users u WHERE u.deleted_at IS NULL ORDER BY u.created_at LIMIT 1)),
                  r.created_at,
                  r.updated_at,
                  r.deleted_at
                FROM core.reminders r
                WHERE r.due_date IS NOT NULL OR r.due_odometer IS NOT NULL;

                -- recurring_costs → pending_items
                INSERT INTO core.pending_items (
                  id, vehicle_id, concept_code, title, due_date, due_odometer_km,
                  repeat_every_months, repeat_every_km, estimated_amount,
                  notify_days_before, notify_km_before, notes, status,
                  completed_at, completed_expense_id, plan_item_id, created_by_user_id,
                  created_at, updated_at, deleted_at)
                SELECT
                  rc.id,
                  rc.vehicle_id,
                  CASE
                    WHEN lower(rc.category) LIKE '%soat%' THEN 'soat'
                    WHEN lower(rc.category) LIKE '%tecno%' THEN 'tecnomecanica'
                    WHEN lower(rc.category) LIKE '%impuesto%' OR lower(rc.category) LIKE '%tax%' OR lower(rc.category) LIKE '%annual%' THEN 'vehicle_tax'
                    WHEN lower(rc.category) LIKE '%seguro%' OR lower(rc.category) LIKE '%insurance%' THEN 'insurance'
                    WHEN lower(rc.category) LIKE '%aceite%' OR lower(rc.category) LIKE '%oil%' THEN 'oil_change'
                    WHEN lower(rc.category) LIKE '%manten%' OR lower(rc.category) = 'maintenance' THEN 'maintenance_general'
                    ELSE 'other'
                  END,
                  CASE
                    WHEN lower(rc.category) LIKE '%soat%'
                      OR lower(rc.category) LIKE '%tecno%'
                      OR lower(rc.category) LIKE '%impuesto%'
                      OR lower(rc.category) LIKE '%tax%'
                      OR lower(rc.category) LIKE '%annual%'
                      OR lower(rc.category) LIKE '%seguro%'
                      OR lower(rc.category) LIKE '%insurance%'
                      OR lower(rc.category) LIKE '%aceite%'
                      OR lower(rc.category) LIKE '%oil%'
                      OR lower(rc.category) LIKE '%manten%'
                      OR lower(rc.category) = 'maintenance'
                    THEN NULL
                    ELSE left(coalesce(nullif(btrim(rc.category), ''), 'Costo recurrente'), 80)
                  END,
                  rc.due_date,
                  NULL,
                  CASE lower(rc.frequency)
                    WHEN 'annual' THEN 12
                    WHEN 'yearly' THEN 12
                    WHEN 'semiannual' THEN 6
                    WHEN 'semester' THEN 6
                    WHEN 'quarterly' THEN 3
                    WHEN 'monthly' THEN 1
                    ELSE NULL
                  END,
                  NULL,
                  rc.estimated_amount,
                  30,
                  500,
                  NULL,
                  'pending',
                  NULL,
                  NULL,
                  NULL,
                  coalesce(
                    (SELECT o.user_id FROM core.vehicle_ownerships o
                     WHERE o.vehicle_id = rc.vehicle_id AND o.deleted_at IS NULL AND o.ended_on IS NULL
                     ORDER BY o.started_on DESC LIMIT 1),
                    (SELECT o.user_id FROM core.vehicle_ownerships o
                     WHERE o.vehicle_id = rc.vehicle_id AND o.deleted_at IS NULL
                     ORDER BY o.started_on DESC LIMIT 1),
                    (SELECT u.id FROM core.users u WHERE u.deleted_at IS NULL ORDER BY u.created_at LIMIT 1)),
                  rc.created_at,
                  rc.updated_at,
                  rc.deleted_at
                FROM core.recurring_costs rc
                WHERE NOT EXISTS (SELECT 1 FROM core.pending_items p WHERE p.id = rc.id);
                """);

            // Keep legacy tables until providers (ws-17); rename out of EF model.
            migrationBuilder.RenameTable(
                name: "reminders",
                schema: "core",
                newName: "reminders_legacy",
                newSchema: "core");

            migrationBuilder.RenameTable(
                name: "recurring_costs",
                schema: "core",
                newName: "recurring_costs_legacy",
                newSchema: "core");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "reminders_legacy",
                schema: "core",
                newName: "reminders",
                newSchema: "core");

            migrationBuilder.RenameTable(
                name: "recurring_costs_legacy",
                schema: "core",
                newName: "recurring_costs",
                newSchema: "core");

            migrationBuilder.Sql("""
                DELETE FROM core.pending_items
                WHERE id IN (SELECT id FROM core.reminders)
                   OR id IN (SELECT id FROM core.recurring_costs);
                """);

            migrationBuilder.DropTable(
                name: "pending_items",
                schema: "core");

            migrationBuilder.DropCheckConstraint(
                name: "ck_vehicles_make_model_or_custom",
                schema: "core",
                table: "vehicles");

            migrationBuilder.DropIndex(
                name: "ix_expenses_vehicle_id_concept_code",
                schema: "core",
                table: "expenses");

            migrationBuilder.DropCheckConstraint(
                name: "ck_expenses_concept_code",
                schema: "core",
                table: "expenses");

            migrationBuilder.DropColumn(
                name: "custom_make",
                schema: "core",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "custom_model",
                schema: "core",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "profile_card_dismissed_at",
                schema: "core",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "removal_reason",
                schema: "core",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "concept_code",
                schema: "core",
                table: "expenses");

            migrationBuilder.DropColumn(
                name: "is_active",
                schema: "core",
                table: "expense_categories");

            migrationBuilder.AlterColumn<string>(
                name: "period",
                schema: "core",
                table: "incomes",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32,
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "activity_id",
                schema: "core",
                table: "incomes",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }
    }
}
