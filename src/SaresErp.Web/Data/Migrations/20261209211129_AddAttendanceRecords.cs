using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaresErp.Data.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261209211129_AddAttendanceRecords")]
public sealed class AddAttendanceRecords : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AttendanceRecords",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                EmployeeId = table.Column<Guid>(type: "uuid", nullable: false),
                Month = table.Column<string>(type: "text", nullable: false),
                WorkDays = table.Column<int>(type: "integer", nullable: false),
                JustifiedAbsences = table.Column<int>(type: "integer", nullable: false),
                UnjustifiedAbsences = table.Column<int>(type: "integer", nullable: false),
                AbsenceDate = table.Column<DateOnly>(type: "date", nullable: true),
                OvertimeHours = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AttendanceRecords", x => x.Id);
                table.ForeignKey(
                    name: "FK_AttendanceRecords_Employees_EmployeeId",
                    column: x => x.EmployeeId,
                    principalTable: "Employees",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });
        migrationBuilder.CreateIndex(
            name: "IX_AttendanceRecords_CompanyId_EmployeeId_Month",
            table: "AttendanceRecords",
            columns: new[] { "CompanyId", "EmployeeId", "Month" },
            unique: true);
        migrationBuilder.CreateIndex(
            name: "IX_AttendanceRecords_EmployeeId",
            table: "AttendanceRecords",
            column: "EmployeeId");
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropTable(name: "AttendanceRecords");
}
