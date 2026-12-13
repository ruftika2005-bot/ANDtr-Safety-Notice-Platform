using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ANDtr_Safety_Notice_Platform.Migrations
{
    /// <inheritdoc />
    public partial class US11_AddIncludeEmployeeNote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Include_Employee_Note",
                table: "SharedNotices",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Include_Employee_Note",
                table: "SharedNotices");
        }
    }
}
