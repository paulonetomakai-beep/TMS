using System.Data;
using Microsoft.EntityFrameworkCore;

namespace SaresErp.Data;

public static class SqliteSchemaUpgrades
{
    public static async Task ApplyAsync(ApplicationDbContext db, CancellationToken cancellationToken = default)
    {
        if (!db.Database.IsSqlite())
            return;

        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS "FreightRoutes" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_FreightRoutes" PRIMARY KEY,
                "CompanyId" TEXT NOT NULL,
                "CreatedAt" INTEGER NOT NULL,
                "CustomerId" TEXT NOT NULL,
                "TripType" TEXT NOT NULL,
                "CargoType" TEXT NOT NULL,
                "LoadLocation" TEXT NOT NULL,
                "UnloadLocation" TEXT NOT NULL,
                "ReturnLocation" TEXT NULL,
                "Itinerary" TEXT NOT NULL,
                "DistanceOutKm" TEXT NOT NULL,
                "DistanceReturnKm" TEXT NOT NULL,
                "FreightPrice" TEXT NOT NULL,
                "InternalDriverBonus" TEXT NOT NULL,
                "IsActive" INTEGER NOT NULL,
                "Notes" TEXT NULL,
                CONSTRAINT "FK_FreightRoutes_Customers_CustomerId"
                    FOREIGN KEY ("CustomerId") REFERENCES "Customers" ("Id") ON DELETE RESTRICT
            );
            CREATE INDEX IF NOT EXISTS "IX_FreightRoutes_CompanyId_CustomerId_IsActive"
                ON "FreightRoutes" ("CompanyId", "CustomerId", "IsActive");
            CREATE INDEX IF NOT EXISTS "IX_FreightRoutes_CustomerId"
                ON "FreightRoutes" ("CustomerId");
            CREATE TABLE IF NOT EXISTS "AttendanceRecords" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_AttendanceRecords" PRIMARY KEY,
                "CompanyId" TEXT NOT NULL,
                "CreatedAt" INTEGER NOT NULL,
                "EmployeeId" TEXT NOT NULL,
                "Month" TEXT NOT NULL,
                "WorkDays" INTEGER NOT NULL,
                "JustifiedAbsences" INTEGER NOT NULL,
                "UnjustifiedAbsences" INTEGER NOT NULL,
                "AbsenceDate" TEXT NULL,
                "OvertimeHours" INTEGER NOT NULL,
                CONSTRAINT "FK_AttendanceRecords_Employees_EmployeeId"
                    FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE RESTRICT
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_AttendanceRecords_CompanyId_EmployeeId_Month"
                ON "AttendanceRecords" ("CompanyId", "EmployeeId", "Month");
            CREATE INDEX IF NOT EXISTS "IX_AttendanceRecords_EmployeeId"
                ON "AttendanceRecords" ("EmployeeId");
            CREATE TABLE IF NOT EXISTS "PayrollEntries" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_PayrollEntries" PRIMARY KEY,
                "CompanyId" TEXT NOT NULL,
                "CreatedAt" INTEGER NOT NULL,
                "EmployeeId" TEXT NOT NULL,
                "Period" TEXT NOT NULL,
                "BaseSalary" TEXT NOT NULL,
                "OtherEarnings" TEXT NOT NULL,
                "Deductions" TEXT NOT NULL,
                "NetSalary" TEXT NOT NULL,
                "Status" TEXT NOT NULL,
                "PaidAt" INTEGER NULL,
                CONSTRAINT "FK_PayrollEntries_Employees_EmployeeId"
                    FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE RESTRICT
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_PayrollEntries_CompanyId_EmployeeId_Period"
                ON "PayrollEntries" ("CompanyId", "EmployeeId", "Period");
            CREATE INDEX IF NOT EXISTS "IX_PayrollEntries_EmployeeId"
                ON "PayrollEntries" ("EmployeeId");
            CREATE TABLE IF NOT EXISTS "EmployeeDeductions" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_EmployeeDeductions" PRIMARY KEY,
                "CompanyId" TEXT NOT NULL,
                "CreatedAt" INTEGER NOT NULL,
                "EmployeeId" TEXT NOT NULL,
                "Description" TEXT NOT NULL,
                "OriginalAmount" TEXT NOT NULL,
                "RemainingBalance" TEXT NOT NULL,
                "MonthlyAmount" TEXT NOT NULL,
                "StartPeriod" TEXT NOT NULL,
                "Status" TEXT NOT NULL,
                CONSTRAINT "FK_EmployeeDeductions_Employees_EmployeeId"
                    FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE RESTRICT
            );
            CREATE INDEX IF NOT EXISTS "IX_EmployeeDeductions_CompanyId_EmployeeId_Status"
                ON "EmployeeDeductions" ("CompanyId", "EmployeeId", "Status");
            CREATE INDEX IF NOT EXISTS "IX_EmployeeDeductions_EmployeeId"
                ON "EmployeeDeductions" ("EmployeeId");
            CREATE TABLE IF NOT EXISTS "PayrollDeductionApplications" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_PayrollDeductionApplications" PRIMARY KEY,
                "CompanyId" TEXT NOT NULL,
                "CreatedAt" INTEGER NOT NULL,
                "PayrollEntryId" TEXT NOT NULL,
                "DeductionId" TEXT NOT NULL,
                "Amount" TEXT NOT NULL,
                CONSTRAINT "FK_PayrollDeductionApplications_PayrollEntries_PayrollEntryId"
                    FOREIGN KEY ("PayrollEntryId") REFERENCES "PayrollEntries" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_PayrollDeductionApplications_EmployeeDeductions_DeductionId"
                    FOREIGN KEY ("DeductionId") REFERENCES "EmployeeDeductions" ("Id") ON DELETE RESTRICT
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_PayrollDeductionApplications_CompanyId_PayrollEntryId_DeductionId"
                ON "PayrollDeductionApplications" ("CompanyId", "PayrollEntryId", "DeductionId");
            CREATE INDEX IF NOT EXISTS "IX_PayrollDeductionApplications_PayrollEntryId"
                ON "PayrollDeductionApplications" ("PayrollEntryId");
            CREATE INDEX IF NOT EXISTS "IX_PayrollDeductionApplications_DeductionId"
                ON "PayrollDeductionApplications" ("DeductionId");
            CREATE TABLE IF NOT EXISTS "EmployeeAllowances" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_EmployeeAllowances" PRIMARY KEY,
                "CompanyId" TEXT NOT NULL,
                "CreatedAt" INTEGER NOT NULL,
                "EmployeeId" TEXT NOT NULL,
                "Type" TEXT NOT NULL,
                "Period" TEXT NOT NULL,
                "Amount" TEXT NOT NULL,
                "Status" TEXT NOT NULL,
                "PaidAt" INTEGER NULL,
                CONSTRAINT "FK_EmployeeAllowances_Employees_EmployeeId"
                    FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE RESTRICT
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_EmployeeAllowances_CompanyId_EmployeeId_Type_Period"
                ON "EmployeeAllowances" ("CompanyId", "EmployeeId", "Type", "Period");
            CREATE INDEX IF NOT EXISTS "IX_EmployeeAllowances_EmployeeId"
                ON "EmployeeAllowances" ("EmployeeId");
            CREATE TABLE IF NOT EXISTS "VacationRecords" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_VacationRecords" PRIMARY KEY,
                "CompanyId" TEXT NOT NULL,
                "CreatedAt" INTEGER NOT NULL,
                "EmployeeId" TEXT NOT NULL,
                "StartDate" TEXT NOT NULL,
                "EndDate" TEXT NOT NULL,
                "Days" INTEGER NOT NULL,
                "Status" TEXT NOT NULL,
                "Notes" TEXT NULL,
                CONSTRAINT "FK_VacationRecords_Employees_EmployeeId"
                    FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE RESTRICT
            );
            CREATE INDEX IF NOT EXISTS "IX_VacationRecords_CompanyId_EmployeeId_StartDate"
                ON "VacationRecords" ("CompanyId", "EmployeeId", "StartDate");
            CREATE INDEX IF NOT EXISTS "IX_VacationRecords_EmployeeId"
                ON "VacationRecords" ("EmployeeId");
            """,
            cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS "DriverSettlements" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_DriverSettlements" PRIMARY KEY,
                "CompanyId" TEXT NOT NULL,
                "CreatedAt" INTEGER NOT NULL,
                "DriverId" TEXT NOT NULL,
                "Reference" TEXT NOT NULL,
                "DriverName" TEXT NOT NULL,
                "PersonalId" TEXT NULL,
                "BankName" TEXT NULL,
                "Iban" TEXT NULL,
                "PeriodStart" TEXT NOT NULL,
                "PeriodEnd" TEXT NOT NULL,
                "FreightTotal" TEXT NOT NULL,
                "FuelDeduction" TEXT NOT NULL,
                "MealDeduction" TEXT NOT NULL,
                "NetFreightTotal" TEXT NOT NULL,
                "ProvisionalSalary" TEXT NOT NULL,
                "EmployerTax" TEXT NOT NULL,
                "TotalDeductions" TEXT NOT NULL,
                "NetAmount" TEXT NOT NULL,
                "Status" TEXT NOT NULL,
                "PaidAt" INTEGER NULL,
                CONSTRAINT "FK_DriverSettlements_Drivers_DriverId"
                    FOREIGN KEY ("DriverId") REFERENCES "Drivers" ("Id") ON DELETE RESTRICT
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_DriverSettlements_CompanyId_Reference"
                ON "DriverSettlements" ("CompanyId", "Reference");
            CREATE INDEX IF NOT EXISTS "IX_DriverSettlements_CompanyId_DriverId_PeriodStart"
                ON "DriverSettlements" ("CompanyId", "DriverId", "PeriodStart");
            CREATE INDEX IF NOT EXISTS "IX_DriverSettlements_DriverId"
                ON "DriverSettlements" ("DriverId");
            CREATE TABLE IF NOT EXISTS "DriverExpenses" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_DriverExpenses" PRIMARY KEY,
                "CompanyId" TEXT NOT NULL,
                "CreatedAt" INTEGER NOT NULL,
                "DriverId" TEXT NOT NULL,
                "VehicleId" TEXT NULL,
                "DriverSettlementId" TEXT NULL,
                "Date" TEXT NOT NULL,
                "Category" TEXT NOT NULL,
                "Description" TEXT NOT NULL,
                "Amount" TEXT NOT NULL,
                CONSTRAINT "FK_DriverExpenses_Drivers_DriverId"
                    FOREIGN KEY ("DriverId") REFERENCES "Drivers" ("Id") ON DELETE RESTRICT,
                CONSTRAINT "FK_DriverExpenses_Vehicles_VehicleId"
                    FOREIGN KEY ("VehicleId") REFERENCES "Vehicles" ("Id") ON DELETE RESTRICT,
                CONSTRAINT "FK_DriverExpenses_DriverSettlements_DriverSettlementId"
                    FOREIGN KEY ("DriverSettlementId") REFERENCES "DriverSettlements" ("Id") ON DELETE RESTRICT
            );
            CREATE INDEX IF NOT EXISTS "IX_DriverExpenses_CompanyId_DriverId_Date"
                ON "DriverExpenses" ("CompanyId", "DriverId", "Date");
            CREATE INDEX IF NOT EXISTS "IX_DriverExpenses_DriverId"
                ON "DriverExpenses" ("DriverId");
            CREATE INDEX IF NOT EXISTS "IX_DriverExpenses_VehicleId"
                ON "DriverExpenses" ("VehicleId");
            CREATE INDEX IF NOT EXISTS "IX_DriverExpenses_DriverSettlementId"
                ON "DriverExpenses" ("DriverSettlementId");
            CREATE TABLE IF NOT EXISTS "DriverSettlementDeductions" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_DriverSettlementDeductions" PRIMARY KEY,
                "SettlementId" TEXT NOT NULL,
                "Description" TEXT NOT NULL,
                "Reference" TEXT NULL,
                "Amount" TEXT NOT NULL,
                CONSTRAINT "FK_DriverSettlementDeductions_DriverSettlements_SettlementId"
                    FOREIGN KEY ("SettlementId") REFERENCES "DriverSettlements" ("Id") ON DELETE CASCADE
            );
            CREATE INDEX IF NOT EXISTS "IX_DriverSettlementDeductions_SettlementId"
                ON "DriverSettlementDeductions" ("SettlementId");
            CREATE TABLE IF NOT EXISTS "DriverSettlementFreights" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_DriverSettlementFreights" PRIMARY KEY,
                "CompanyId" TEXT NOT NULL,
                "CreatedAt" INTEGER NOT NULL,
                "SettlementId" TEXT NOT NULL,
                "FreightId" TEXT NOT NULL,
                CONSTRAINT "FK_DriverSettlementFreights_DriverSettlements_SettlementId"
                    FOREIGN KEY ("SettlementId") REFERENCES "DriverSettlements" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_DriverSettlementFreights_Freights_FreightId"
                    FOREIGN KEY ("FreightId") REFERENCES "Freights" ("Id") ON DELETE RESTRICT
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_DriverSettlementFreights_CompanyId_FreightId"
                ON "DriverSettlementFreights" ("CompanyId", "FreightId");
            CREATE INDEX IF NOT EXISTS "IX_DriverSettlementFreights_CompanyId_SettlementId"
                ON "DriverSettlementFreights" ("CompanyId", "SettlementId");
            CREATE INDEX IF NOT EXISTS "IX_DriverSettlementFreights_SettlementId"
                ON "DriverSettlementFreights" ("SettlementId");
            CREATE INDEX IF NOT EXISTS "IX_DriverSettlementFreights_FreightId"
                ON "DriverSettlementFreights" ("FreightId");
            """,
            cancellationToken);

        var driverColumns = await GetColumnNamesAsync(db, "Drivers", cancellationToken);
        if (!driverColumns.Contains("LicenceCategory"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Drivers" ADD COLUMN "LicenceCategory" TEXT NULL;""", cancellationToken);
        if (!driverColumns.Contains("PersonalId"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Drivers" ADD COLUMN "PersonalId" TEXT NULL;""", cancellationToken);
        if (!driverColumns.Contains("BankName"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Drivers" ADD COLUMN "BankName" TEXT NULL;""", cancellationToken);
        if (!driverColumns.Contains("Iban"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Drivers" ADD COLUMN "Iban" TEXT NULL;""", cancellationToken);
        if (!driverColumns.Contains("Phone"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Drivers" ADD COLUMN "Phone" TEXT NULL;""", cancellationToken);

        var fuelColumns = await GetColumnNamesAsync(db, "FuelRecords", cancellationToken);
        if (!fuelColumns.Contains("DriverSettlementId"))
            await db.Database.ExecuteSqlRawAsync(
                """ALTER TABLE "FuelRecords" ADD COLUMN "DriverSettlementId" TEXT NULL REFERENCES "DriverSettlements" ("Id") ON DELETE RESTRICT;""",
                cancellationToken);
        await db.Database.ExecuteSqlRawAsync(
            """CREATE INDEX IF NOT EXISTS "IX_FuelRecords_DriverSettlementId" ON "FuelRecords" ("DriverSettlementId");""",
            cancellationToken);

        var freightColumns = await GetColumnNamesAsync(db, "Freights", cancellationToken);
        if (!freightColumns.Contains("DriverBonus"))
            await db.Database.ExecuteSqlRawAsync(
                """ALTER TABLE "Freights" ADD COLUMN "DriverBonus" TEXT NOT NULL DEFAULT '0';""",
                cancellationToken);
        if (!freightColumns.Contains("FreightRouteId"))
            await db.Database.ExecuteSqlRawAsync(
                """ALTER TABLE "Freights" ADD COLUMN "FreightRouteId" TEXT NULL REFERENCES "FreightRoutes" ("Id") ON DELETE RESTRICT;""",
                cancellationToken);
        await db.Database.ExecuteSqlRawAsync(
            """CREATE INDEX IF NOT EXISTS "IX_Freights_FreightRouteId" ON "Freights" ("FreightRouteId");""",
            cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS "ExpenseInvoices" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_ExpenseInvoices" PRIMARY KEY,
                "CompanyId" TEXT NOT NULL,
                "CreatedAt" INTEGER NOT NULL,
                "SupplierId" TEXT NOT NULL,
                "Reference" TEXT NOT NULL,
                "Description" TEXT NOT NULL,
                "IssueDate" TEXT NOT NULL,
                "DueDate" TEXT NOT NULL,
                "Amount" TEXT NOT NULL,
                "AmountPaid" TEXT NOT NULL,
                "Status" TEXT NOT NULL,
                "AccountingPosted" INTEGER NOT NULL,
                "ExpenseAccount" TEXT NULL,
                "PayablesAccount" TEXT NULL,
                CONSTRAINT "FK_ExpenseInvoices_Suppliers_SupplierId" FOREIGN KEY ("SupplierId") REFERENCES "Suppliers" ("Id") ON DELETE RESTRICT
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_ExpenseInvoices_CompanyId_Reference" ON "ExpenseInvoices" ("CompanyId", "Reference");
            CREATE INDEX IF NOT EXISTS "IX_ExpenseInvoices_SupplierId" ON "ExpenseInvoices" ("SupplierId");
            CREATE TABLE IF NOT EXISTS "SupplierPayments" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_SupplierPayments" PRIMARY KEY,
                "CompanyId" TEXT NOT NULL,
                "CreatedAt" INTEGER NOT NULL,
                "ExpenseInvoiceId" TEXT NOT NULL,
                "Amount" TEXT NOT NULL,
                "Date" TEXT NOT NULL,
                "Reference" TEXT NOT NULL,
                CONSTRAINT "FK_SupplierPayments_ExpenseInvoices_ExpenseInvoiceId" FOREIGN KEY ("ExpenseInvoiceId") REFERENCES "ExpenseInvoices" ("Id") ON DELETE RESTRICT
            );
            CREATE INDEX IF NOT EXISTS "IX_SupplierPayments_CompanyId_ExpenseInvoiceId" ON "SupplierPayments" ("CompanyId", "ExpenseInvoiceId");
            CREATE INDEX IF NOT EXISTS "IX_SupplierPayments_ExpenseInvoiceId" ON "SupplierPayments" ("ExpenseInvoiceId");
            CREATE TABLE IF NOT EXISTS "BackToBackContracts" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_BackToBackContracts" PRIMARY KEY,
                "CompanyId" TEXT NOT NULL,
                "CreatedAt" INTEGER NOT NULL,
                "CustomerInvoiceId" TEXT NOT NULL,
                "ExpenseInvoiceId" TEXT NOT NULL,
                "SupplierId" TEXT NOT NULL,
                "Reference" TEXT NOT NULL,
                "Amount" TEXT NOT NULL,
                "Status" TEXT NOT NULL,
                CONSTRAINT "FK_BackToBackContracts_Invoices_CustomerInvoiceId" FOREIGN KEY ("CustomerInvoiceId") REFERENCES "Invoices" ("Id") ON DELETE RESTRICT,
                CONSTRAINT "FK_BackToBackContracts_ExpenseInvoices_ExpenseInvoiceId" FOREIGN KEY ("ExpenseInvoiceId") REFERENCES "ExpenseInvoices" ("Id") ON DELETE RESTRICT,
                CONSTRAINT "FK_BackToBackContracts_Suppliers_SupplierId" FOREIGN KEY ("SupplierId") REFERENCES "Suppliers" ("Id") ON DELETE RESTRICT
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_BackToBackContracts_CompanyId_Reference" ON "BackToBackContracts" ("CompanyId", "Reference");
            CREATE INDEX IF NOT EXISTS "IX_BackToBackContracts_CustomerInvoiceId" ON "BackToBackContracts" ("CustomerInvoiceId");
            CREATE INDEX IF NOT EXISTS "IX_BackToBackContracts_ExpenseInvoiceId" ON "BackToBackContracts" ("ExpenseInvoiceId");
            CREATE INDEX IF NOT EXISTS "IX_BackToBackContracts_SupplierId" ON "BackToBackContracts" ("SupplierId");
            CREATE TABLE IF NOT EXISTS "WorkOrderLines" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_WorkOrderLines" PRIMARY KEY,
                "CompanyId" TEXT NOT NULL,
                "CreatedAt" INTEGER NOT NULL,
                "WorkOrderId" TEXT NOT NULL,
                "Type" TEXT NOT NULL,
                "Description" TEXT NOT NULL,
                "Quantity" TEXT NOT NULL,
                "UnitCost" TEXT NOT NULL,
                "ItemId" TEXT NULL,
                "SupplierId" TEXT NULL,
                CONSTRAINT "FK_WorkOrderLines_WorkOrders_WorkOrderId" FOREIGN KEY ("WorkOrderId") REFERENCES "WorkOrders" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_WorkOrderLines_WarehouseItems_ItemId" FOREIGN KEY ("ItemId") REFERENCES "WarehouseItems" ("Id") ON DELETE RESTRICT,
                CONSTRAINT "FK_WorkOrderLines_Suppliers_SupplierId" FOREIGN KEY ("SupplierId") REFERENCES "Suppliers" ("Id") ON DELETE RESTRICT
            );
            CREATE INDEX IF NOT EXISTS "IX_WorkOrderLines_CompanyId_WorkOrderId" ON "WorkOrderLines" ("CompanyId", "WorkOrderId");
            CREATE INDEX IF NOT EXISTS "IX_WorkOrderLines_WorkOrderId" ON "WorkOrderLines" ("WorkOrderId");
            CREATE INDEX IF NOT EXISTS "IX_WorkOrderLines_ItemId" ON "WorkOrderLines" ("ItemId");
            CREATE INDEX IF NOT EXISTS "IX_WorkOrderLines_SupplierId" ON "WorkOrderLines" ("SupplierId");
            CREATE TABLE IF NOT EXISTS "UserModulePermissions" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_UserModulePermissions" PRIMARY KEY,
                "CompanyId" TEXT NOT NULL,
                "CreatedAt" INTEGER NOT NULL,
                "UserId" TEXT NOT NULL,
                "ModuleKey" TEXT NOT NULL,
                "CanView" INTEGER NOT NULL,
                "CanEdit" INTEGER NOT NULL,
                CONSTRAINT "FK_UserModulePermissions_AspNetUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON DELETE CASCADE
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_UserModulePermissions_CompanyId_UserId_ModuleKey" ON "UserModulePermissions" ("CompanyId", "UserId", "ModuleKey");
            CREATE INDEX IF NOT EXISTS "IX_UserModulePermissions_UserId" ON "UserModulePermissions" ("UserId");
            """,
            cancellationToken);

        var supplierColumns = await GetColumnNamesAsync(db, "Suppliers", cancellationToken);
        if (!supplierColumns.Contains("Address"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Suppliers" ADD COLUMN "Address" TEXT NULL;""", cancellationToken);
        if (!supplierColumns.Contains("ContactPerson"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Suppliers" ADD COLUMN "ContactPerson" TEXT NULL;""", cancellationToken);
        if (!supplierColumns.Contains("BankName"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Suppliers" ADD COLUMN "BankName" TEXT NULL;""", cancellationToken);
        if (!supplierColumns.Contains("Iban"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Suppliers" ADD COLUMN "Iban" TEXT NULL;""", cancellationToken);
        if (!supplierColumns.Contains("PaymentTermDays"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Suppliers" ADD COLUMN "PaymentTermDays" INTEGER NOT NULL DEFAULT 0;""", cancellationToken);

        var companyColumns = await GetColumnNamesAsync(db, "Companies", cancellationToken);
        if (!companyColumns.Contains("PayablesAccount"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Companies" ADD COLUMN "PayablesAccount" TEXT NULL;""", cancellationToken);
        if (!companyColumns.Contains("ExpenseAccount"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Companies" ADD COLUMN "ExpenseAccount" TEXT NULL;""", cancellationToken);

        var vehicleColumns = await GetColumnNamesAsync(db, "Vehicles", cancellationToken);
        if (!vehicleColumns.Contains("Vin"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Vehicles" ADD COLUMN "Vin" TEXT NULL;""", cancellationToken);
        if (!vehicleColumns.Contains("ChassisNumber"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Vehicles" ADD COLUMN "ChassisNumber" TEXT NULL;""", cancellationToken);
        if (!vehicleColumns.Contains("CurrentLocation"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Vehicles" ADD COLUMN "CurrentLocation" TEXT NULL;""", cancellationToken);
        if (!vehicleColumns.Contains("Notes"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Vehicles" ADD COLUMN "Notes" TEXT NULL;""", cancellationToken);
        if (!vehicleColumns.Contains("Year"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Vehicles" ADD COLUMN "Year" INTEGER NULL;""", cancellationToken);
        if (!vehicleColumns.Contains("AcquisitionDate"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Vehicles" ADD COLUMN "AcquisitionDate" TEXT NULL;""", cancellationToken);
        if (!vehicleColumns.Contains("InsuranceExpiresOn"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Vehicles" ADD COLUMN "InsuranceExpiresOn" TEXT NULL;""", cancellationToken);
        if (!vehicleColumns.Contains("InspectionExpiresOn"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "Vehicles" ADD COLUMN "InspectionExpiresOn" TEXT NULL;""", cancellationToken);

        var workOrderColumns = await GetColumnNamesAsync(db, "WorkOrders", cancellationToken);
        if (!workOrderColumns.Contains("SupplierId"))
            await db.Database.ExecuteSqlRawAsync(
                """ALTER TABLE "WorkOrders" ADD COLUMN "SupplierId" TEXT NULL REFERENCES "Suppliers" ("Id") ON DELETE RESTRICT;""",
                cancellationToken);
        if (!workOrderColumns.Contains("OdometerKm"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "WorkOrders" ADD COLUMN "OdometerKm" TEXT NULL;""", cancellationToken);
        if (!workOrderColumns.Contains("StartedAt"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "WorkOrders" ADD COLUMN "StartedAt" INTEGER NULL;""", cancellationToken);
        if (!workOrderColumns.Contains("ReturnedAt"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "WorkOrders" ADD COLUMN "ReturnedAt" INTEGER NULL;""", cancellationToken);
        await db.Database.ExecuteSqlRawAsync("""CREATE INDEX IF NOT EXISTS "IX_WorkOrders_SupplierId" ON "WorkOrders" ("SupplierId");""", cancellationToken);

        var journalColumns = await GetColumnNamesAsync(db, "JournalEntries", cancellationToken);
        if (!journalColumns.Contains("EntryDate"))
            await db.Database.ExecuteSqlRawAsync(
                """ALTER TABLE "JournalEntries" ADD COLUMN "EntryDate" TEXT NOT NULL DEFAULT '0001-01-01';""",
                cancellationToken);
        await db.Database.ExecuteSqlRawAsync(
            """UPDATE "JournalEntries" SET "EntryDate" = date('now') WHERE "EntryDate" = '0001-01-01';""",
            cancellationToken);
        await db.Database.ExecuteSqlRawAsync(
            """CREATE INDEX IF NOT EXISTS "IX_JournalEntries_CompanyId_EntryDate" ON "JournalEntries" ("CompanyId", "EntryDate");""",
            cancellationToken);

        var expenseInvoiceColumns = await GetColumnNamesAsync(db, "ExpenseInvoices", cancellationToken);
        if (!expenseInvoiceColumns.Contains("ExpenseAccount"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "ExpenseInvoices" ADD COLUMN "ExpenseAccount" TEXT NULL;""", cancellationToken);
        if (!expenseInvoiceColumns.Contains("PayablesAccount"))
            await db.Database.ExecuteSqlRawAsync("""ALTER TABLE "ExpenseInvoices" ADD COLUMN "PayablesAccount" TEXT NULL;""", cancellationToken);
    }

    private static async Task<HashSet<string>> GetColumnNamesAsync(
        ApplicationDbContext db,
        string tableName,
        CancellationToken cancellationToken)
    {
        var connection = db.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen)
            await db.Database.OpenConnectionAsync(cancellationToken);

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = $"PRAGMA table_info(\"{tableName}\");";
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var columns = new HashSet<string>(StringComparer.Ordinal);
            while (await reader.ReadAsync(cancellationToken))
                columns.Add(reader.GetString(1));
            return columns;
        }
        finally
        {
            if (!wasOpen)
                await db.Database.CloseConnectionAsync();
        }
    }
}
