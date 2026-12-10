namespace SaresErp.Tests;

internal static class WorkflowCheckRunner
{
    private static async Task<int> Main()
    {
        var tests = new (string Name, Func<ErpServiceTests, Task> Run)[]
        {
            (nameof(ErpServiceTests.OnlyCompanyOwnerCanManageUsers), test => test.OnlyCompanyOwnerCanManageUsers()),
            (nameof(ErpServiceTests.FreightRoutesAreValidatedCompanyScopedAndOwnerDeleted), test => test.FreightRoutesAreValidatedCompanyScopedAndOwnerDeleted()),
            (nameof(ErpServiceTests.SqliteRouteSchemaUpgradeIsIdempotent), test => test.SqliteRouteSchemaUpgradeIsIdempotent()),
            (nameof(ErpServiceTests.ExpiryAlertsIncludeOverdueAndUpcomingButExcludeBeyond90Days), test => test.ExpiryAlertsIncludeOverdueAndUpcomingButExcludeBeyond90Days()),
            (nameof(ErpServiceTests.DriverFreightSummaryUsesClosedFreightAndStoredRouteBonus), test => test.DriverFreightSummaryUsesClosedFreightAndStoredRouteBonus()),
            (nameof(ErpServiceTests.ContractorSettlementCalculatesHistoricalRatesAndPreventsDoubleSettlement), test => test.ContractorSettlementCalculatesHistoricalRatesAndPreventsDoubleSettlement()),
            (nameof(ErpServiceTests.AttendanceUpsertsByEmployeeAndMonthAndRequiresAbsenceDate), test => test.AttendanceUpsertsByEmployeeAndMonthAndRequiresAbsenceDate()),
            (nameof(ErpServiceTests.HumanResourcesFlowsUseExplicitValuesAndApplyDeductionsOnce), test => test.HumanResourcesFlowsUseExplicitValuesAndApplyDeductionsOnce()),
            (nameof(ErpServiceTests.DashboardLoadsWithSqliteDateFilters), test => test.DashboardLoadsWithSqliteDateFilters()),
            (nameof(ErpServiceTests.OpeningStockIsTraceableAndCannotBeOverdrawn), test => test.OpeningStockIsTraceableAndCannotBeOverdrawn()),
            (nameof(ErpServiceTests.VehicleUnderMaintenanceCannotBeAssignedToFreight), test => test.VehicleUnderMaintenanceCannotBeAssignedToFreight()),
            (nameof(ErpServiceTests.InvoiceAndReceiptCreateBalancedJournalEntries), test => test.InvoiceAndReceiptCreateBalancedJournalEntries()),
            (nameof(ErpServiceTests.SupplierPaymentsAndBackToBackRequireReceivedCustomerInvoice), test => test.SupplierPaymentsAndBackToBackRequireReceivedCustomerInvoice()),
            (nameof(ErpServiceTests.ModulePermissionsRestrictStaffAndOwnerKeepsFullAccess), test => test.ModulePermissionsRestrictStaffAndOwnerKeepsFullAccess()),
            (nameof(ErpServiceTests.AccountingReportProducesJournalAndBalanceForSelectedPeriod), test => test.AccountingReportProducesJournalAndBalanceForSelectedPeriod()),
            (nameof(ErpServiceTests.CompanyDataCannotBeReadOrChangedAcrossTenantBoundary), test => test.CompanyDataCannotBeReadOrChangedAcrossTenantBoundary()),
            (nameof(ErpServiceTests.DocumentDownloadsAreScopedToTheAuthenticatedCompany), test => test.DocumentDownloadsAreScopedToTheAuthenticatedCompany())
        };
        var failed = 0;
        foreach (var (name, run) in tests)
        {
            var test = new ErpServiceTests();
            try
            {
                await test.InitializeAsync();
                await run(test);
                Console.WriteLine($"PASS {name}");
            }
            catch (Exception exception)
            {
                failed++;
                Console.Error.WriteLine($"FAIL {name}: {exception}");
            }
            finally
            {
                await test.CleanupAsync();
            }
        }

        Console.WriteLine($"{tests.Length - failed}/{tests.Length} workflow checks passed.");
        return failed == 0 ? 0 : 1;
    }
}
