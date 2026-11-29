using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ANDtr_Safety_Notice_Platform.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateSqlServer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EquipmentTypes",
                columns: table => new
                {
                    EquipmentType_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentTypes", x => x.EquipmentType_ID);
                });

            migrationBuilder.CreateTable(
                name: "Manufacturers",
                columns: table => new
                {
                    Manufacturer_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Manufacturer_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manufacturers", x => x.Manufacturer_ID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    User_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, collation: "Latin1_General_100_CI_AS"),
                    Password_Hash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Company_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.User_ID);
                });

            migrationBuilder.CreateTable(
                name: "Notices",
                columns: table => new
                {
                    Notice_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manufacturer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EquipmentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manufacturer_ID = table.Column<int>(type: "int", nullable: true),
                    EquipmentType_ID = table.Column<int>(type: "int", nullable: true),
                    Summary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HazardRisk = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RecommendedAction = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SourceUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DatePublished = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notices", x => x.Notice_ID);
                    table.ForeignKey(
                        name: "FK_Notices_EquipmentTypes_EquipmentType_ID",
                        column: x => x.EquipmentType_ID,
                        principalTable: "EquipmentTypes",
                        principalColumn: "EquipmentType_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Notices_Manufacturers_Manufacturer_ID",
                        column: x => x.Manufacturer_ID,
                        principalTable: "Manufacturers",
                        principalColumn: "Manufacturer_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "EquipmentTypes",
                columns: new[] { "EquipmentType_ID", "Description", "Type_Name" },
                values: new object[,]
                {
                    { 1, "", "Infusion Pump" },
                    { 2, "", "Ventilator" },
                    { 3, "", "Defibrillator" }
                });

            migrationBuilder.InsertData(
                table: "Manufacturers",
                columns: new[] { "Manufacturer_ID", "Country", "Manufacturer_Name" },
                values: new object[,]
                {
                    { 1, "", "MediCorp" },
                    { 2, "", "BreathTech" },
                    { 3, "", "CardioSafe" }
                });

            migrationBuilder.InsertData(
                table: "Notices",
                columns: new[] { "Notice_ID", "DatePublished", "Description", "EquipmentType", "EquipmentType_ID", "HazardRisk", "Manufacturer", "Manufacturer_ID", "RecommendedAction", "Severity", "SourceUrl", "Summary", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "Infusion Pump", 1, "", "MediCorp", 1, "", "High", "", "Dosage error risk", "Infusion Pump Recall" },
                    { 2, new DateTime(2026, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "Ventilator", 2, "", "BreathTech", 2, "", "Medium", "", "Firmware bug fix", "Ventilator Software Update" },
                    { 3, new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "", "Defibrillator", 3, "", "CardioSafe", 3, "", "High", "", "Battery may fail early", "Defibrillator Battery Alert" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Notices_EquipmentType_ID",
                table: "Notices",
                column: "EquipmentType_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Notices_Manufacturer_ID",
                table: "Notices",
                column: "Manufacturer_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Notices");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "EquipmentTypes");

            migrationBuilder.DropTable(
                name: "Manufacturers");
        }
    }
}
