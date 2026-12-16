using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ANDtr_Safety_Notice_Platform.Migrations
{
    /// <inheritdoc />
    public partial class CompleteDatabaseEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Model",
                table: "Notices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Notice_Reference",
                table: "Notices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Serial_Numbers",
                table: "Notices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Review_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Employee_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Review_ID);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_Employee_ID",
                        column: x => x.Employee_ID,
                        principalTable: "Users",
                        principalColumn: "User_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SearchSynonyms",
                columns: table => new
                {
                    Synonym_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Term = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Similar_Term = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SearchSynonyms", x => x.Synonym_ID);
                });

            migrationBuilder.CreateTable(
                name: "ReviewGroups",
                columns: table => new
                {
                    Group_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Review_ID = table.Column<int>(type: "int", nullable: false),
                    Group_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Display_Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReviewGroups", x => x.Group_ID);
                    table.ForeignKey(
                        name: "FK_ReviewGroups_Reviews_Review_ID",
                        column: x => x.Review_ID,
                        principalTable: "Reviews",
                        principalColumn: "Review_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SharedFindings",
                columns: table => new
                {
                    Shared_Finding_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Review_ID = table.Column<int>(type: "int", nullable: false),
                    Customer_ID = table.Column<int>(type: "int", nullable: false),
                    Shared_By_User_ID = table.Column<int>(type: "int", nullable: false),
                    Shared_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Finding_Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Analysis_Finding = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SharedFindings", x => x.Shared_Finding_ID);
                    table.ForeignKey(
                        name: "FK_SharedFindings_Reviews_Review_ID",
                        column: x => x.Review_ID,
                        principalTable: "Reviews",
                        principalColumn: "Review_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SharedFindings_Users_Customer_ID",
                        column: x => x.Customer_ID,
                        principalTable: "Users",
                        principalColumn: "User_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SharedFindings_Users_Shared_By_User_ID",
                        column: x => x.Shared_By_User_ID,
                        principalTable: "Users",
                        principalColumn: "User_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReviewNotices",
                columns: table => new
                {
                    Review_Notice_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Review_ID = table.Column<int>(type: "int", nullable: false),
                    Notice_ID = table.Column<int>(type: "int", nullable: false),
                    Employee_Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Added_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Group_ID = table.Column<int>(type: "int", nullable: true),
                    Display_Order = table.Column<int>(type: "int", nullable: false),
                    Is_Shared = table.Column<bool>(type: "bit", nullable: false),
                    Analysis_Finding = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReviewNotices", x => x.Review_Notice_ID);
                    table.ForeignKey(
                        name: "FK_ReviewNotices_Notices_Notice_ID",
                        column: x => x.Notice_ID,
                        principalTable: "Notices",
                        principalColumn: "Notice_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReviewNotices_ReviewGroups_Group_ID",
                        column: x => x.Group_ID,
                        principalTable: "ReviewGroups",
                        principalColumn: "Group_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReviewNotices_Reviews_Review_ID",
                        column: x => x.Review_ID,
                        principalTable: "Reviews",
                        principalColumn: "Review_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Comment_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Shared_Finding_ID = table.Column<int>(type: "int", nullable: false),
                    User_ID = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Read_At = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Employee_Reply = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Replied_By = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Comment_ID);
                    table.ForeignKey(
                        name: "FK_Comments_SharedFindings_Shared_Finding_ID",
                        column: x => x.Shared_Finding_ID,
                        principalTable: "SharedFindings",
                        principalColumn: "Shared_Finding_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Comments_Users_Replied_By",
                        column: x => x.Replied_By,
                        principalTable: "Users",
                        principalColumn: "User_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Comments_Users_User_ID",
                        column: x => x.User_ID,
                        principalTable: "Users",
                        principalColumn: "User_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SharedNotices",
                columns: table => new
                {
                    Shared_Finding_ID = table.Column<int>(type: "int", nullable: false),
                    Review_Notice_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SharedNotices", x => new { x.Shared_Finding_ID, x.Review_Notice_ID });
                    table.ForeignKey(
                        name: "FK_SharedNotices_ReviewNotices_Review_Notice_ID",
                        column: x => x.Review_Notice_ID,
                        principalTable: "ReviewNotices",
                        principalColumn: "Review_Notice_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SharedNotices_SharedFindings_Shared_Finding_ID",
                        column: x => x.Shared_Finding_ID,
                        principalTable: "SharedFindings",
                        principalColumn: "Shared_Finding_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Notices",
                keyColumn: "Notice_ID",
                keyValue: 1,
                columns: new[] { "Model", "Notice_Reference", "Serial_Numbers" },
                values: new object[] { "", "", "" });

            migrationBuilder.UpdateData(
                table: "Notices",
                keyColumn: "Notice_ID",
                keyValue: 2,
                columns: new[] { "Model", "Notice_Reference", "Serial_Numbers" },
                values: new object[] { "", "", "" });

            migrationBuilder.UpdateData(
                table: "Notices",
                keyColumn: "Notice_ID",
                keyValue: 3,
                columns: new[] { "Model", "Notice_Reference", "Serial_Numbers" },
                values: new object[] { "", "", "" });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_Replied_By",
                table: "Comments",
                column: "Replied_By");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_Shared_Finding_ID",
                table: "Comments",
                column: "Shared_Finding_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_User_ID",
                table: "Comments",
                column: "User_ID");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewGroups_Review_ID",
                table: "ReviewGroups",
                column: "Review_ID");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewNotices_Group_ID",
                table: "ReviewNotices",
                column: "Group_ID");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewNotices_Notice_ID",
                table: "ReviewNotices",
                column: "Notice_ID");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewNotices_Review_ID",
                table: "ReviewNotices",
                column: "Review_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_Employee_ID",
                table: "Reviews",
                column: "Employee_ID");

            migrationBuilder.CreateIndex(
                name: "IX_SharedFindings_Customer_ID",
                table: "SharedFindings",
                column: "Customer_ID");

            migrationBuilder.CreateIndex(
                name: "IX_SharedFindings_Review_ID",
                table: "SharedFindings",
                column: "Review_ID");

            migrationBuilder.CreateIndex(
                name: "IX_SharedFindings_Shared_By_User_ID",
                table: "SharedFindings",
                column: "Shared_By_User_ID");

            migrationBuilder.CreateIndex(
                name: "IX_SharedNotices_Review_Notice_ID",
                table: "SharedNotices",
                column: "Review_Notice_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "SearchSynonyms");

            migrationBuilder.DropTable(
                name: "SharedNotices");

            migrationBuilder.DropTable(
                name: "ReviewNotices");

            migrationBuilder.DropTable(
                name: "SharedFindings");

            migrationBuilder.DropTable(
                name: "ReviewGroups");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropColumn(
                name: "Model",
                table: "Notices");

            migrationBuilder.DropColumn(
                name: "Notice_Reference",
                table: "Notices");

            migrationBuilder.DropColumn(
                name: "Serial_Numbers",
                table: "Notices");
        }
    }
}
