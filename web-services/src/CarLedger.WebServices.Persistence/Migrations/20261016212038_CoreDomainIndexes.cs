using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarLedger.WebServices.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CoreDomainIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_vehicle_ownerships_user_id",
                schema: "core",
                table: "vehicle_ownerships");

            migrationBuilder.DropIndex(
                name: "ix_vehicle_field_changes_user_id",
                schema: "core",
                table: "vehicle_field_changes");

            migrationBuilder.DropIndex(
                name: "ix_reminders_vehicle_id",
                schema: "core",
                table: "reminders");

            migrationBuilder.DropIndex(
                name: "ix_regulatory_rules_vehicle_class_id",
                schema: "core",
                table: "regulatory_rules");

            migrationBuilder.DropIndex(
                name: "ix_recurring_costs_vehicle_id",
                schema: "core",
                table: "recurring_costs");

            migrationBuilder.DropIndex(
                name: "ix_maintenance_items_maintenance_record_id",
                schema: "core",
                table: "maintenance_items");

            migrationBuilder.DropIndex(
                name: "ix_attachments_vehicle_id",
                schema: "core",
                table: "attachments");

            migrationBuilder.CreateIndex(
                name: "ix_vehicles_status",
                schema: "core",
                table: "vehicles",
                column: "status",
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_ownerships_user_id_ended_on",
                schema: "core",
                table: "vehicle_ownerships",
                columns: new[] { "user_id", "ended_on" });

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_ownerships_vehicle_id_started_on",
                schema: "core",
                table: "vehicle_ownerships",
                columns: new[] { "vehicle_id", "started_on" });

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_field_changes_user_id_changed_at",
                schema: "core",
                table: "vehicle_field_changes",
                columns: new[] { "user_id", "changed_at" });

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_activities_vehicle_id_started_on",
                schema: "core",
                table: "vehicle_activities",
                columns: new[] { "vehicle_id", "started_on" });

            migrationBuilder.CreateIndex(
                name: "ix_users_email",
                schema: "core",
                table: "users",
                column: "email");

            migrationBuilder.CreateIndex(
                name: "ix_reminders_vehicle_id_due_date",
                schema: "core",
                table: "reminders",
                columns: new[] { "vehicle_id", "due_date" });

            migrationBuilder.CreateIndex(
                name: "ix_reminders_vehicle_id_due_odometer",
                schema: "core",
                table: "reminders",
                columns: new[] { "vehicle_id", "due_odometer" });

            migrationBuilder.CreateIndex(
                name: "ix_reminders_vehicle_id_status",
                schema: "core",
                table: "reminders",
                columns: new[] { "vehicle_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_regulatory_rules_rule_type_city_id_valid_from",
                schema: "core",
                table: "regulatory_rules",
                columns: new[] { "rule_type", "city_id", "valid_from" });

            migrationBuilder.CreateIndex(
                name: "ix_regulatory_rules_rule_type_department_id_valid_from",
                schema: "core",
                table: "regulatory_rules",
                columns: new[] { "rule_type", "department_id", "valid_from" });

            migrationBuilder.CreateIndex(
                name: "ix_regulatory_rules_vehicle_class_id_service_type_id",
                schema: "core",
                table: "regulatory_rules",
                columns: new[] { "vehicle_class_id", "service_type_id" });

            migrationBuilder.CreateIndex(
                name: "ix_recurring_costs_vehicle_id_category",
                schema: "core",
                table: "recurring_costs",
                columns: new[] { "vehicle_id", "category" });

            migrationBuilder.CreateIndex(
                name: "ix_recurring_costs_vehicle_id_due_date",
                schema: "core",
                table: "recurring_costs",
                columns: new[] { "vehicle_id", "due_date" });

            migrationBuilder.CreateIndex(
                name: "ix_maintenance_items_maintenance_record_id_item_type",
                schema: "core",
                table: "maintenance_items",
                columns: new[] { "maintenance_record_id", "item_type" });

            migrationBuilder.CreateIndex(
                name: "ix_incomes_vehicle_id_activity_id_event_date",
                schema: "core",
                table: "incomes",
                columns: new[] { "vehicle_id", "activity_id", "event_date" });

            migrationBuilder.CreateIndex(
                name: "ix_fuel_logs_vehicle_id_is_full_tank_event_date",
                schema: "core",
                table: "fuel_logs",
                columns: new[] { "vehicle_id", "is_full_tank", "event_date" });

            migrationBuilder.CreateIndex(
                name: "ix_expenses_vehicle_id_category_id_event_date",
                schema: "core",
                table: "expenses",
                columns: new[] { "vehicle_id", "category_id", "event_date" });

            migrationBuilder.CreateIndex(
                name: "ix_cities_name",
                schema: "core",
                table: "cities",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "ix_attachments_related_entity_type_related_entity_id",
                schema: "core",
                table: "attachments",
                columns: new[] { "related_entity_type", "related_entity_id" });

            migrationBuilder.CreateIndex(
                name: "ix_attachments_vehicle_id_attachment_type",
                schema: "core",
                table: "attachments",
                columns: new[] { "vehicle_id", "attachment_type" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_vehicles_status",
                schema: "core",
                table: "vehicles");

            migrationBuilder.DropIndex(
                name: "ix_vehicle_ownerships_user_id_ended_on",
                schema: "core",
                table: "vehicle_ownerships");

            migrationBuilder.DropIndex(
                name: "ix_vehicle_ownerships_vehicle_id_started_on",
                schema: "core",
                table: "vehicle_ownerships");

            migrationBuilder.DropIndex(
                name: "ix_vehicle_field_changes_user_id_changed_at",
                schema: "core",
                table: "vehicle_field_changes");

            migrationBuilder.DropIndex(
                name: "ix_vehicle_activities_vehicle_id_started_on",
                schema: "core",
                table: "vehicle_activities");

            migrationBuilder.DropIndex(
                name: "ix_users_email",
                schema: "core",
                table: "users");

            migrationBuilder.DropIndex(
                name: "ix_reminders_vehicle_id_due_date",
                schema: "core",
                table: "reminders");

            migrationBuilder.DropIndex(
                name: "ix_reminders_vehicle_id_due_odometer",
                schema: "core",
                table: "reminders");

            migrationBuilder.DropIndex(
                name: "ix_reminders_vehicle_id_status",
                schema: "core",
                table: "reminders");

            migrationBuilder.DropIndex(
                name: "ix_regulatory_rules_rule_type_city_id_valid_from",
                schema: "core",
                table: "regulatory_rules");

            migrationBuilder.DropIndex(
                name: "ix_regulatory_rules_rule_type_department_id_valid_from",
                schema: "core",
                table: "regulatory_rules");

            migrationBuilder.DropIndex(
                name: "ix_regulatory_rules_vehicle_class_id_service_type_id",
                schema: "core",
                table: "regulatory_rules");

            migrationBuilder.DropIndex(
                name: "ix_recurring_costs_vehicle_id_category",
                schema: "core",
                table: "recurring_costs");

            migrationBuilder.DropIndex(
                name: "ix_recurring_costs_vehicle_id_due_date",
                schema: "core",
                table: "recurring_costs");

            migrationBuilder.DropIndex(
                name: "ix_maintenance_items_maintenance_record_id_item_type",
                schema: "core",
                table: "maintenance_items");

            migrationBuilder.DropIndex(
                name: "ix_incomes_vehicle_id_activity_id_event_date",
                schema: "core",
                table: "incomes");

            migrationBuilder.DropIndex(
                name: "ix_fuel_logs_vehicle_id_is_full_tank_event_date",
                schema: "core",
                table: "fuel_logs");

            migrationBuilder.DropIndex(
                name: "ix_expenses_vehicle_id_category_id_event_date",
                schema: "core",
                table: "expenses");

            migrationBuilder.DropIndex(
                name: "ix_cities_name",
                schema: "core",
                table: "cities");

            migrationBuilder.DropIndex(
                name: "ix_attachments_related_entity_type_related_entity_id",
                schema: "core",
                table: "attachments");

            migrationBuilder.DropIndex(
                name: "ix_attachments_vehicle_id_attachment_type",
                schema: "core",
                table: "attachments");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_ownerships_user_id",
                schema: "core",
                table: "vehicle_ownerships",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_field_changes_user_id",
                schema: "core",
                table: "vehicle_field_changes",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_reminders_vehicle_id",
                schema: "core",
                table: "reminders",
                column: "vehicle_id");

            migrationBuilder.CreateIndex(
                name: "ix_regulatory_rules_vehicle_class_id",
                schema: "core",
                table: "regulatory_rules",
                column: "vehicle_class_id");

            migrationBuilder.CreateIndex(
                name: "ix_recurring_costs_vehicle_id",
                schema: "core",
                table: "recurring_costs",
                column: "vehicle_id");

            migrationBuilder.CreateIndex(
                name: "ix_maintenance_items_maintenance_record_id",
                schema: "core",
                table: "maintenance_items",
                column: "maintenance_record_id");

            migrationBuilder.CreateIndex(
                name: "ix_attachments_vehicle_id",
                schema: "core",
                table: "attachments",
                column: "vehicle_id");
        }
    }
}
