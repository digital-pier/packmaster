using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace packmaster_api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cargo_vehicles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    YearStart = table.Column<int>(type: "integer", nullable: true),
                    YearEnd = table.Column<int>(type: "integer", nullable: true),
                    Make = table.Column<string>(type: "text", nullable: false),
                    Model = table.Column<string>(type: "text", nullable: false),
                    Trim = table.Column<string>(type: "text", nullable: true),
                    SeatsUpCuFt = table.Column<decimal>(type: "numeric", nullable: true),
                    SeatsDownCuFt = table.Column<decimal>(type: "numeric", nullable: true),
                    CargoLIn = table.Column<decimal>(type: "numeric", nullable: true),
                    CargoWIn = table.Column<decimal>(type: "numeric", nullable: true),
                    CargoHIn = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cargo_vehicles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "item_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CanonicalName = table.Column<string>(type: "text", nullable: false),
                    Category = table.Column<string>(type: "text", nullable: false),
                    Subcategory = table.Column<string>(type: "text", nullable: true),
                    DimensionTier = table.Column<int>(type: "integer", nullable: false),
                    AiL = table.Column<decimal>(type: "numeric", nullable: true),
                    AiW = table.Column<decimal>(type: "numeric", nullable: true),
                    AiH = table.Column<decimal>(type: "numeric", nullable: true),
                    VerifiedL = table.Column<decimal>(type: "numeric", nullable: true),
                    VerifiedW = table.Column<decimal>(type: "numeric", nullable: true),
                    VerifiedH = table.Column<decimal>(type: "numeric", nullable: true),
                    VerifiedWeightLbs = table.Column<decimal>(type: "numeric", nullable: true),
                    CrowdL = table.Column<decimal>(type: "numeric", nullable: true),
                    CrowdW = table.Column<decimal>(type: "numeric", nullable: true),
                    CrowdH = table.Column<decimal>(type: "numeric", nullable: true),
                    SubmissionCount = table.Column<int>(type: "integer", nullable: false),
                    ConfidenceScore = table.Column<int>(type: "integer", nullable: false),
                    Aliases = table.Column<string[]>(type: "text[]", nullable: true),
                    Brand = table.Column<string>(type: "text", nullable: true),
                    ModelNumber = table.Column<string>(type: "text", nullable: true),
                    Upc = table.Column<string>(type: "text", nullable: true),
                    TypicalFlags = table.Column<string>(type: "text", nullable: true),
                    IsOrientationLocked = table.Column<bool>(type: "boolean", nullable: false),
                    MaxStackWeightLbs = table.Column<decimal>(type: "numeric", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_item_catalog", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "pack_sessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ContainerType = table.Column<string>(type: "text", nullable: false),
                    ContainerRefId = table.Column<Guid>(type: "uuid", nullable: true),
                    ContainerName = table.Column<string>(type: "text", nullable: true),
                    ContainerLIn = table.Column<decimal>(type: "numeric", nullable: false),
                    ContainerWIn = table.Column<decimal>(type: "numeric", nullable: false),
                    ContainerHIn = table.Column<decimal>(type: "numeric", nullable: false),
                    ContainerVolCuFt = table.Column<decimal>(type: "numeric", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    EfficiencyScore = table.Column<int>(type: "integer", nullable: true),
                    AiModelVersion = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pack_sessions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "rental_trucks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Company = table.Column<string>(type: "text", nullable: false),
                    SizeLabel = table.Column<string>(type: "text", nullable: false),
                    CargoLIn = table.Column<decimal>(type: "numeric", nullable: false),
                    CargoWIn = table.Column<decimal>(type: "numeric", nullable: false),
                    CargoHIn = table.Column<decimal>(type: "numeric", nullable: false),
                    VolumeCuFt = table.Column<decimal>(type: "numeric", nullable: false),
                    MaxLoadLbs = table.Column<int>(type: "integer", nullable: true),
                    RecommendedRooms = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rental_trucks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "user_corrections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SessionItemId = table.Column<Guid>(type: "uuid", nullable: true),
                    ItemCatalogId = table.Column<Guid>(type: "uuid", nullable: true),
                    AiL = table.Column<decimal>(type: "numeric", nullable: true),
                    AiW = table.Column<decimal>(type: "numeric", nullable: true),
                    AiH = table.Column<decimal>(type: "numeric", nullable: true),
                    CorrectedL = table.Column<decimal>(type: "numeric", nullable: true),
                    CorrectedW = table.Column<decimal>(type: "numeric", nullable: true),
                    CorrectedH = table.Column<decimal>(type: "numeric", nullable: true),
                    DeltaPct = table.Column<decimal>(type: "numeric", nullable: true),
                    ConfirmedWithoutEdit = table.Column<bool>(type: "boolean", nullable: false),
                    ContainerType = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_corrections", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_beds",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    YearStart = table.Column<int>(type: "integer", nullable: true),
                    YearEnd = table.Column<int>(type: "integer", nullable: true),
                    Make = table.Column<string>(type: "text", nullable: false),
                    Model = table.Column<string>(type: "text", nullable: false),
                    BedLengthLabel = table.Column<string>(type: "text", nullable: true),
                    BedLIn = table.Column<decimal>(type: "numeric", nullable: false),
                    BedWIn = table.Column<decimal>(type: "numeric", nullable: false),
                    BedDIn = table.Column<decimal>(type: "numeric", nullable: false),
                    VolumeCuFt = table.Column<decimal>(type: "numeric", nullable: true),
                    PayloadLbs = table.Column<int>(type: "integer", nullable: true),
                    Source = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vehicle_beds", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "packing_plans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Steps = table.Column<string>(type: "text", nullable: false),
                    EfficiencyScore = table.Column<int>(type: "integer", nullable: true),
                    VolumeUsedCuFt = table.Column<decimal>(type: "numeric", nullable: true),
                    VolumePct = table.Column<int>(type: "integer", nullable: true),
                    SafetyScore = table.Column<int>(type: "integer", nullable: true),
                    BalanceWarning = table.Column<bool>(type: "boolean", nullable: false),
                    Warnings = table.Column<string[]>(type: "text[]", nullable: false),
                    AlgorithmVersion = table.Column<string>(type: "text", nullable: false),
                    GeneratedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_packing_plans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_packing_plans_pack_sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "pack_sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "session_items",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemCatalogId = table.Column<Guid>(type: "uuid", nullable: true),
                    DisplayName = table.Column<string>(type: "text", nullable: false),
                    FinalLIn = table.Column<decimal>(type: "numeric", nullable: false),
                    FinalWIn = table.Column<decimal>(type: "numeric", nullable: false),
                    FinalHIn = table.Column<decimal>(type: "numeric", nullable: false),
                    WeightLbs = table.Column<decimal>(type: "numeric", nullable: true),
                    DimensionSource = table.Column<string>(type: "text", nullable: false),
                    WasCorrected = table.Column<bool>(type: "boolean", nullable: false),
                    CorrectionDeltaPct = table.Column<decimal>(type: "numeric", nullable: true),
                    Flags = table.Column<string[]>(type: "text[]", nullable: false),
                    PackStepOrder = table.Column<int>(type: "integer", nullable: true),
                    PackZone = table.Column<string>(type: "text", nullable: true),
                    PackPosition = table.Column<string>(type: "text", nullable: true),
                    ConfirmedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_session_items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_session_items_item_catalog_ItemCatalogId",
                        column: x => x.ItemCatalogId,
                        principalTable: "item_catalog",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_session_items_pack_sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "pack_sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_packing_plans_SessionId",
                table: "packing_plans",
                column: "SessionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_session_items_ItemCatalogId",
                table: "session_items",
                column: "ItemCatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_session_items_SessionId",
                table: "session_items",
                column: "SessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cargo_vehicles");

            migrationBuilder.DropTable(
                name: "packing_plans");

            migrationBuilder.DropTable(
                name: "rental_trucks");

            migrationBuilder.DropTable(
                name: "session_items");

            migrationBuilder.DropTable(
                name: "user_corrections");

            migrationBuilder.DropTable(
                name: "vehicle_beds");

            migrationBuilder.DropTable(
                name: "item_catalog");

            migrationBuilder.DropTable(
                name: "pack_sessions");
        }
    }
}
