using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaresErp.Data.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261209210154_AddDriverSettlements")]
public sealed class AddDriverSettlements : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "DriverSettlements",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DriverId = table.Column<Guid>(type: "uuid", nullable: false),
                Reference = table.Column<string>(type: "text", nullable: false),
                DriverName = table.Column<string>(type: "text", nullable: false),
                PersonalId = table.Column<string>(type: "text", nullable: true),
                BankName = table.Column<string>(type: "text", nullable: true),
                Iban = table.Column<string>(type: "text", nullable: true),
                PeriodStart = table.Column<DateOnly>(type: "date", nullable: false),
                PeriodEnd = table.Column<DateOnly>(type: "date", nullable: false),
                FreightTotal = table.Column<decimal>(type: "numeric", nullable: false),
                FuelDeduction = table.Column<decimal>(type: "numeric", nullable: false),
                MealDeduction = table.Column<decimal>(type: "numeric", nullable: false),
                NetFreightTotal = table.Column<decimal>(type: "numeric", nullable: false),
                ProvisionalSalary = table.Column<decimal>(type: "numeric", nullable: false),
                EmployerTax = table.Column<decimal>(type: "numeric", nullable: false),
                TotalDeductions = table.Column<decimal>(type: "numeric", nullable: false),
                NetAmount = table.Column<decimal>(type: "numeric", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                PaidAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DriverSettlements", x => x.Id);
                table.ForeignKey(
                    name: "FK_DriverSettlements_Drivers_DriverId",
                    column: x => x.DriverId,
                    principalTable: "Drivers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "DriverExpenses",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DriverId = table.Column<Guid>(type: "uuid", nullable: false),
                VehicleId = table.Column<Guid>(type: "uuid", nullable: true),
                DriverSettlementId = table.Column<Guid>(type: "uuid", nullable: true),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                Category = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                Amount = table.Column<decimal>(type: "numeric", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DriverExpenses", x => x.Id);
                table.ForeignKey(
                    name: "FK_DriverExpenses_DriverSettlements_DriverSettlementId",
                    column: x => x.DriverSettlementId,
                    principalTable: "DriverSettlements",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DriverExpenses_Drivers_DriverId",
                    column: x => x.DriverId,
                    principalTable: "Drivers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DriverExpenses_Vehicles_VehicleId",
                    column: x => x.VehicleId,
                    principalTable: "Vehicles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "DriverSettlementDeductions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SettlementId = table.Column<Guid>(type: "uuid", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                Reference = table.Column<string>(type: "text", nullable: true),
                Amount = table.Column<decimal>(type: "numeric", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DriverSettlementDeductions", x => x.Id);
                table.ForeignKey(
                    name: "FK_DriverSettlementDeductions_DriverSettlements_SettlementId",
                    column: x => x.SettlementId,
                    principalTable: "DriverSettlements",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "DriverSettlementFreights",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                SettlementId = table.Column<Guid>(type: "uuid", nullable: false),
                FreightId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DriverSettlementFreights", x => x.Id);
                table.ForeignKey(
                    name: "FK_DriverSettlementFreights_DriverSettlements_SettlementId",
                    column: x => x.SettlementId,
                    principalTable: "DriverSettlements",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_DriverSettlementFreights_Freights_FreightId",
                    column: x => x.FreightId,
                    principalTable: "Freights",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.AddColumn<string>(name: "LicenceCategory", table: "Drivers", type: "text", nullable: true);
        migrationBuilder.AddColumn<string>(name: "PersonalId", table: "Drivers", type: "text", nullable: true);
        migrationBuilder.AddColumn<string>(name: "BankName", table: "Drivers", type: "text", nullable: true);
        migrationBuilder.AddColumn<string>(name: "Iban", table: "Drivers", type: "text", nullable: true);
        migrationBuilder.AddColumn<string>(name: "Phone", table: "Drivers", type: "text", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "DriverSettlementId", table: "FuelRecords", type: "uuid", nullable: true);
        migrationBuilder.CreateIndex(name: "IX_DriverSettlements_CompanyId_Reference", table: "DriverSettlements", columns: new[] { "CompanyId", "Reference" }, unique: true);
        migrationBuilder.CreateIndex(name: "IX_DriverSettlements_CompanyId_DriverId_PeriodStart", table: "DriverSettlements", columns: new[] { "CompanyId", "DriverId", "PeriodStart" });
        migrationBuilder.CreateIndex(name: "IX_DriverSettlements_DriverId", table: "DriverSettlements", column: "DriverId");
        migrationBuilder.CreateIndex(name: "IX_DriverExpenses_CompanyId_DriverId_Date", table: "DriverExpenses", columns: new[] { "CompanyId", "DriverId", "Date" });
        migrationBuilder.CreateIndex(name: "IX_DriverExpenses_DriverId", table: "DriverExpenses", column: "DriverId");
        migrationBuilder.CreateIndex(name: "IX_DriverExpenses_VehicleId", table: "DriverExpenses", column: "VehicleId");
        migrationBuilder.CreateIndex(name: "IX_DriverExpenses_DriverSettlementId", table: "DriverExpenses", column: "DriverSettlementId");
        migrationBuilder.CreateIndex(name: "IX_DriverSettlementDeductions_SettlementId", table: "DriverSettlementDeductions", column: "SettlementId");
        migrationBuilder.CreateIndex(name: "IX_DriverSettlementFreights_CompanyId_FreightId", table: "DriverSettlementFreights", columns: new[] { "CompanyId", "FreightId" }, unique: true);
        migrationBuilder.CreateIndex(name: "IX_DriverSettlementFreights_CompanyId_SettlementId", table: "DriverSettlementFreights", columns: new[] { "CompanyId", "SettlementId" });
        migrationBuilder.CreateIndex(name: "IX_DriverSettlementFreights_SettlementId", table: "DriverSettlementFreights", column: "SettlementId");
        migrationBuilder.CreateIndex(name: "IX_DriverSettlementFreights_FreightId", table: "DriverSettlementFreights", column: "FreightId");
        migrationBuilder.CreateIndex(name: "IX_FuelRecords_DriverSettlementId", table: "FuelRecords", column: "DriverSettlementId");
        migrationBuilder.AddForeignKey(name: "FK_FuelRecords_DriverSettlements_DriverSettlementId", table: "FuelRecords", column: "DriverSettlementId", principalTable: "DriverSettlements", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "FK_FuelRecords_DriverSettlements_DriverSettlementId", table: "FuelRecords");
        migrationBuilder.DropTable(name: "DriverExpenses");
        migrationBuilder.DropTable(name: "DriverSettlementDeductions");
        migrationBuilder.DropTable(name: "DriverSettlementFreights");
        migrationBuilder.DropTable(name: "DriverSettlements");
        migrationBuilder.DropColumn(name: "LicenceCategory", table: "Drivers");
        migrationBuilder.DropColumn(name: "PersonalId", table: "Drivers");
        migrationBuilder.DropColumn(name: "BankName", table: "Drivers");
        migrationBuilder.DropColumn(name: "Iban", table: "Drivers");
        migrationBuilder.DropColumn(name: "Phone", table: "Drivers");
        migrationBuilder.DropColumn(name: "DriverSettlementId", table: "FuelRecords");
    }
}
