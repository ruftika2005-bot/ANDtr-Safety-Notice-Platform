using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ANDtr_Safety_Notice_Platform.Migrations
{
    /// <inheritdoc />
    public partial class AddFDAPropertiesToNotice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ClassificationDate",
                table: "Notices",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FEINumber",
                table: "Notices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProductCode",
                table: "Notices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProductCodeName",
                table: "Notices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RecallClass",
                table: "Notices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RegulationNumber",
                table: "Notices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "TerminationDate",
                table: "Notices",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Notices",
                keyColumn: "Notice_ID",
                keyValue: 1,
                columns: new[] { "ClassificationDate", "FEINumber", "ProductCode", "ProductCodeName", "RecallClass", "RegulationNumber", "TerminationDate" },
                values: new object[] { null, "", "", "", "", "", null });

            migrationBuilder.UpdateData(
                table: "Notices",
                keyColumn: "Notice_ID",
                keyValue: 2,
                columns: new[] { "ClassificationDate", "FEINumber", "ProductCode", "ProductCodeName", "RecallClass", "RegulationNumber", "TerminationDate" },
                values: new object[] { null, "", "", "", "", "", null });

            migrationBuilder.UpdateData(
                table: "Notices",
                keyColumn: "Notice_ID",
                keyValue: 3,
                columns: new[] { "ClassificationDate", "FEINumber", "ProductCode", "ProductCodeName", "RecallClass", "RegulationNumber", "TerminationDate" },
                values: new object[] { null, "", "", "", "", "", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClassificationDate",
                table: "Notices");

            migrationBuilder.DropColumn(
                name: "FEINumber",
                table: "Notices");

            migrationBuilder.DropColumn(
                name: "ProductCode",
                table: "Notices");

            migrationBuilder.DropColumn(
                name: "ProductCodeName",
                table: "Notices");

            migrationBuilder.DropColumn(
                name: "RecallClass",
                table: "Notices");

            migrationBuilder.DropColumn(
                name: "RegulationNumber",
                table: "Notices");

            migrationBuilder.DropColumn(
                name: "TerminationDate",
                table: "Notices");
        }
    }
}
