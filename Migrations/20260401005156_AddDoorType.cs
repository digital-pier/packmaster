using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace packmaster_api.Migrations
{
    /// <inheritdoc />
    public partial class AddDoorType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DoorType",
                table: "rental_trucks",
                type: "text",
                nullable: false,
                defaultValue: "rear_open");

            // Set existing trucks to rear_open
            migrationBuilder.Sql("UPDATE rental_trucks SET \"DoorType\" = 'rear_open' WHERE \"DoorType\" = '' OR \"DoorType\" IS NULL;");

            migrationBuilder.AddColumn<string>(
                name: "DoorType",
                table: "pack_sessions",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DoorType",
                table: "rental_trucks");

            migrationBuilder.DropColumn(
                name: "DoorType",
                table: "pack_sessions");
        }
    }
}
