using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarLedger.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddMunicipalityNormalizedName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "normalized_name",
                table: "municipalities",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "normalized_name",
                table: "municipalities");
        }
    }
}
