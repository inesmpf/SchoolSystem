using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddSchoolPeriodsStageOne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SchoolPeriodId",
                table: "Grades",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SchoolPeriods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AcademicYear = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                    Term = table.Column<int>(type: "int", nullable: false),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolPeriods", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Grades_SchoolPeriodId",
                table: "Grades",
                column: "SchoolPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolPeriods_AcademicYear_Term",
                table: "SchoolPeriods",
                columns: new[] { "AcademicYear", "Term" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Grades_SchoolPeriods_SchoolPeriodId",
                table: "Grades",
                column: "SchoolPeriodId",
                principalTable: "SchoolPeriods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Grades_SchoolPeriods_SchoolPeriodId",
                table: "Grades");

            migrationBuilder.DropTable(
                name: "SchoolPeriods");

            migrationBuilder.DropIndex(
                name: "IX_Grades_SchoolPeriodId",
                table: "Grades");

            migrationBuilder.DropColumn(
                name: "SchoolPeriodId",
                table: "Grades");
        }
    }
}
