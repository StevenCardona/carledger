using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarLedger.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddOdometerCorrectionReason : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "reason",
                table: "odometer_readings",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "reason",
                table: "odometer_readings");
        }
    }
}
