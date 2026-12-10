using System.Security.Claims;
using System.Globalization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace SaresErp.Data;

public sealed class ErpValidationException(string message) : Exception(message);

public sealed record DashboardSnapshot(
    string CompanyName,
    int OpenFreights,
    int VehiclesAvailable,
    int ActiveWorkOrders,
    int LowStockItems,
    decimal Receivables,
    decimal MonthRevenue,
    IReadOnlyList<FreightRow> RecentFreights,
    IReadOnlyList<string> AttentionItems);

public sealed record FreightRow(
    Guid Id,
    string Reference,
    string CustomerName,
    string Route,
    string Status,
    decimal Revenue,
    string? VehicleRegistration);

public sealed record DocumentDownload(Stream Content, string FileName);

public sealed record ExpiryAlert(string EntityType, Guid EntityId, string Description, DateOnly ExpiresOn, int DaysUntilExpiry);
public sealed record DriverFreightSummary(Guid DriverId, string DriverName, bool IsExternal, int FreightCount, decimal FreightRevenue, decimal DriverBonus);
public sealed record DriverSettlementFreightRow(Guid FreightId, string Reference, string CustomerName, string Route, DateTimeOffset? ClosedAt, decimal Revenue);
public sealed record DriverSettlementPreview(
    Guid DriverId,
    string DriverName,
    string? PersonalId,
    string? BankName,
    string? Iban,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    IReadOnlyList<DriverSettlementFreightRow> Freights,
    decimal FreightTotal,
    decimal FuelDeduction,
    decimal MealDeduction,
    decimal NetFreightTotal,
    decimal ProvisionalSalary,
    decimal EmployerTax);
public sealed record DriverSettlementDeductionInput(string Description, string? Reference, decimal Amount);

public sealed record WorkspaceSnapshot(
    IReadOnlyList<Customer> Customers,
    IReadOnlyList<Supplier> Suppliers,
    IReadOnlyList<Employee> Employees,
    IReadOnlyList<AttendanceRecord> AttendanceRecords,
    IReadOnlyList<PayrollEntry> PayrollEntries,
    IReadOnlyList<PayrollDeductionApplication> PayrollDeductionApplications,
    IReadOnlyList<EmployeeAllowance> EmployeeAllowances,
    IReadOnlyList<VacationRecord> VacationRecords,
    IReadOnlyList<EmployeeDeduction> EmployeeDeductions,
    IReadOnlyList<Driver> Drivers,
    IReadOnlyList<Vehicle> Vehicles,
    IReadOnlyList<Freight> Freights,
    IReadOnlyList<FreightRoute> Routes,
    IReadOnlyList<WarehouseItem> Items,
    IReadOnlyList<StockMovement> Movements,
    IReadOnlyList<WorkOrder> WorkOrders,
    IReadOnlyList<WorkOrderLine> WorkOrderLines,
    IReadOnlyList<FuelRecord> FuelRecords,
    IReadOnlyList<DriverExpense> DriverExpenses,
    IReadOnlyList<DriverSettlement> DriverSettlements,
    IReadOnlyList<DriverSettlementDeduction> DriverSettlementDeductions,
    IReadOnlyList<DriverSettlementFreight> DriverSettlementFreights,
    IReadOnlyList<PurchaseRequest> Purchases,
    IReadOnlyList<ExpenseInvoice> ExpenseInvoices,
    IReadOnlyList<SupplierPayment> SupplierPayments,
    IReadOnlyList<BackToBackContract> BackToBackContracts,
    IReadOnlyList<Invoice> Invoices,
    IReadOnlyList<Payment> Payments,
    IReadOnlyList<JournalEntry> JournalEntries,
    IReadOnlyList<ErpDocument> Documents,
    IReadOnlyList<AuditRecord> AuditRecords,
    IReadOnlyList<UserModulePermission> UserModulePermissions);

public sealed partial class ErpService(
    IDbContextFactory<ApplicationDbContext> contextFactory,
    AuthenticationStateProvider authenticationStateProvider,
    IErpDocumentStorage documentStorage)
{
    private const long MaxDocumentSize = 20 * 1024 * 1024;
    private static readonly HashSet<string> DriverExpenseCategories =
        new(StringComparer.Ordinal) { "Alimentação", "Portagens", "Avarias", "Gasosas", "Multas", "Outras" };
    private static readonly HashSet<string> AllowedDocumentExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".pdf", ".png", ".jpg", ".jpeg", ".docx", ".xlsx", ".csv", ".txt" };
    private static readonly string[] FreightFlow =
        ["Solicitado", "Planeado", "Em curso", "Entregue", "Encerrado"];

    public async Task<DashboardSnapshot> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var company = await db.Companies.AsNoTracking().SingleAsync(x => x.Id == scope.CompanyId, cancellationToken);
        var startOfMonth = new DateTimeOffset(DateTimeOffset.UtcNow.Year, DateTimeOffset.UtcNow.Month, 1, 0, 0, 0, TimeSpan.Zero);
        var openFreights = await db.Freights.CountAsync(x => x.CompanyId == scope.CompanyId && x.Status != "Encerrado", cancellationToken);
        var availableVehicles = await db.Vehicles.CountAsync(x => x.CompanyId == scope.CompanyId && x.IsOperational && !x.InMaintenance, cancellationToken);
        var activeWorkOrders = await db.WorkOrders.CountAsync(x => x.CompanyId == scope.CompanyId && x.Status != "Concluída", cancellationToken);
        var lowStock = await db.WarehouseItems.CountAsync(x => x.CompanyId == scope.CompanyId && x.QuantityOnHand < x.MinimumQuantity, cancellationToken);
        var receivables = await db.Invoices.Where(x => x.CompanyId == scope.CompanyId && x.Status == "Confirmada")
            .SumAsync(x => (decimal?)(x.Amount - x.AmountPaid), cancellationToken) ?? 0m;
        var monthRevenue = await db.Invoices.Where(x => x.CompanyId == scope.CompanyId && x.CreatedAt >= startOfMonth && x.Status != "Rascunho")
            .SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0m;

        var latest = await (
            from freight in db.Freights.AsNoTracking()
            join customer in db.Customers.AsNoTracking() on freight.CustomerId equals customer.Id
            join vehicle in db.Vehicles.AsNoTracking() on freight.VehicleId equals vehicle.Id into vehicleGroup
            from vehicle in vehicleGroup.DefaultIfEmpty()
            where freight.CompanyId == scope.CompanyId
            orderby freight.CreatedAt descending
            select new FreightRow(freight.Id, freight.Reference, customer.Name,
                $"{freight.Origin} → {freight.Destination}", freight.Status, freight.Revenue, vehicle == null ? null : vehicle.Registration))
            .Take(6).ToListAsync(cancellationToken);

        var attention = new List<string>();
        if (company.ReceivablesAccount is null || company.RevenueAccount is null)
            attention.Add("Configure as contas de clientes e de proveitos para confirmar facturas.");
        if (lowStock > 0)
            attention.Add($"{lowStock} artigo(s) abaixo do stock mínimo.");
        if (activeWorkOrders > 0)
            attention.Add($"{activeWorkOrders} ordem(ns) de manutenção em aberto.");
        if (openFreights > 0)
            attention.Add($"{openFreights} frete(s) ainda não encerrados.");
        var unpostedFuelCosts = await db.FuelRecords.CountAsync(x => x.CompanyId == scope.CompanyId && !x.AccountingPosted, cancellationToken);
        var unpostedWorkOrderCosts = await db.WorkOrders.CountAsync(x => x.CompanyId == scope.CompanyId && x.Status == "Concluída" && !x.AccountingPosted, cancellationToken);
        if (unpostedFuelCosts + unpostedWorkOrderCosts > 0)
            attention.Add($"{unpostedFuelCosts + unpostedWorkOrderCosts} custo(s) operacional(is) aguardam integração contabilística configurada.");

        return new(company.Name, openFreights, availableVehicles, activeWorkOrders, lowStock, receivables, monthRevenue, latest, attention);
    }

    private static DateTimeOffset ToLocalDayStart(DateOnly date) =>
        new(DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue), DateTimeKind.Local));

    public async Task<WorkspaceSnapshot> GetWorkspaceAsync(CancellationToken cancellationToken = default)
    {
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var customers = await db.Customers.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderBy(x => x.Name).ToListAsync(cancellationToken);
        var suppliers = await db.Suppliers.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderBy(x => x.Name).ToListAsync(cancellationToken);
        var employees = await db.Employees.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderBy(x => x.Name).ToListAsync(cancellationToken);
        var attendanceRecords = await db.AttendanceRecords.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId)
            .OrderByDescending(x => x.Month).ThenBy(x => x.EmployeeId).ToListAsync(cancellationToken);
        var payrollEntries = await db.PayrollEntries.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId)
            .OrderByDescending(x => x.Period).ThenBy(x => x.EmployeeId).ToListAsync(cancellationToken);
        var payrollApplications = await db.PayrollDeductionApplications.AsNoTracking()
            .Where(x => db.PayrollEntries.Any(p => p.Id == x.PayrollEntryId && p.CompanyId == scope.CompanyId))
            .ToListAsync(cancellationToken);
        var employeeAllowances = await db.EmployeeAllowances.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId)
            .OrderByDescending(x => x.Period).ThenBy(x => x.EmployeeId).ToListAsync(cancellationToken);
        var vacationRecords = await db.VacationRecords.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId)
            .OrderByDescending(x => x.StartDate).ToListAsync(cancellationToken);
        var employeeDeductions = await db.EmployeeDeductions.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId)
            .OrderBy(x => x.Status).ThenBy(x => x.EmployeeId).ToListAsync(cancellationToken);
        var drivers = await db.Drivers.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderBy(x => x.Name).ToListAsync(cancellationToken);
        var vehicles = await db.Vehicles.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderBy(x => x.Registration).ToListAsync(cancellationToken);
        var freights = await db.Freights.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
        var routes = await db.FreightRoutes.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId)
            .OrderBy(x => x.Itinerary).ToListAsync(cancellationToken);
        var items = await db.WarehouseItems.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderBy(x => x.Name).ToListAsync(cancellationToken);
        var movements = await db.StockMovements.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderByDescending(x => x.CreatedAt).Take(100).ToListAsync(cancellationToken);
        var workOrders = await db.WorkOrders.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
        var workOrderLines = await db.WorkOrderLines.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).ToListAsync(cancellationToken);
        var fuelRecords = await db.FuelRecords.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderByDescending(x => x.Date).Take(100).ToListAsync(cancellationToken);
        var driverExpenses = await db.DriverExpenses.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderByDescending(x => x.Date).Take(200).ToListAsync(cancellationToken);
        var driverSettlements = await db.DriverSettlements.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
        var settlementDeductions = await db.DriverSettlementDeductions.AsNoTracking()
            .Where(x => db.DriverSettlements.Any(s => s.Id == x.SettlementId && s.CompanyId == scope.CompanyId)).ToListAsync(cancellationToken);
        var settlementFreights = await db.DriverSettlementFreights.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).ToListAsync(cancellationToken);
        var purchases = await db.PurchaseRequests.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
        var expenseInvoices = await db.ExpenseInvoices.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderByDescending(x => x.IssueDate).ToListAsync(cancellationToken);
        var supplierPayments = await db.SupplierPayments.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderByDescending(x => x.Date).ToListAsync(cancellationToken);
        var backToBackContracts = await db.BackToBackContracts.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
        var invoices = await db.Invoices.AsNoTracking().Include(x => x.Lines).Where(x => x.CompanyId == scope.CompanyId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
        var payments = await db.Payments.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderByDescending(x => x.Date).Take(100).ToListAsync(cancellationToken);
        var journalEntries = await db.JournalEntries.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderByDescending(x => x.CreatedAt).Take(100).ToListAsync(cancellationToken);
        var documents = await db.ErpDocuments.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
        var auditRecords = await db.AuditRecords.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).OrderByDescending(x => x.CreatedAt).Take(100).ToListAsync(cancellationToken);
        var permissions = await db.UserModulePermissions.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).ToListAsync(cancellationToken);
        return new(customers, suppliers, employees, attendanceRecords, payrollEntries, payrollApplications, employeeAllowances,
            vacationRecords, employeeDeductions, drivers, vehicles, freights, routes, items, movements, workOrders, workOrderLines,
            fuelRecords, driverExpenses, driverSettlements, settlementDeductions, settlementFreights, purchases, expenseInvoices,
            supplierPayments, backToBackContracts, invoices, payments, journalEntries, documents, auditRecords, permissions);
    }

    public async Task<Company> GetCompanyAsync(CancellationToken cancellationToken = default)
    {
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.Companies.AsNoTracking().SingleAsync(x => x.Id == scope.CompanyId, cancellationToken);
    }

    public async Task<IReadOnlyList<ExpiryAlert>> GetExpiryAlertsAsync(CancellationToken cancellationToken = default)
    {
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var today = DateOnly.FromDateTime(DateTime.Today);
        var limit = today.AddDays(90);
        var alerts = await db.ErpDocuments.AsNoTracking()
            .Where(x => x.CompanyId == scope.CompanyId && x.ExpiresOn != null && x.ExpiresOn <= limit)
            .Select(x => new ExpiryAlert(x.EntityType, x.EntityId, x.Name, x.ExpiresOn!.Value, 0))
            .ToListAsync(cancellationToken);
        var licences = await db.Drivers.AsNoTracking()
            .Where(x => x.CompanyId == scope.CompanyId && x.LicenceExpiresOn != null && x.LicenceExpiresOn <= limit)
            .Select(x => new ExpiryAlert("Motorista", x.Id, $"Carta de condução · {x.Name}", x.LicenceExpiresOn!.Value, 0))
            .ToListAsync(cancellationToken);
        return alerts.Concat(licences)
            .Select(x => x with { DaysUntilExpiry = x.ExpiresOn.DayNumber - today.DayNumber })
            .OrderBy(x => x.DaysUntilExpiry)
            .ThenBy(x => x.Description)
            .ToArray();
    }

    public async Task<IReadOnlyList<DriverFreightSummary>> GetDriverFreightSummaryAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        if (to < from)
            throw new ErpValidationException("O fim do período não pode anteceder o início.");

        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var start = ToLocalDayStart(from);
        var end = ToLocalDayStart(to.AddDays(1));
        var freights = await db.Freights.AsNoTracking()
            .Where(x => x.CompanyId == scope.CompanyId && x.Status == "Encerrado" && x.DriverId != null &&
                        x.ClosedAt >= start && x.ClosedAt < end)
            .Select(x => new { x.DriverId, x.Revenue, x.DriverBonus })
            .ToListAsync(cancellationToken);
        var driverIds = freights.Select(x => x.DriverId!.Value).Distinct().ToArray();
        var drivers = await db.Drivers.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId && driverIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        return freights.GroupBy(x => x.DriverId!.Value)
            .Select(group =>
            {
                var driver = drivers[group.Key];
                return new DriverFreightSummary(
                    driver.Id,
                    driver.Name,
                    driver.IsExternal,
                    group.Count(),
                    group.Sum(x => x.Revenue),
                    group.Sum(x => x.DriverBonus));
            })
            .OrderBy(x => x.DriverName)
            .ToArray();
    }

    public async Task<DriverSettlementPreview> GetDriverSettlementPreviewAsync(
        Guid driverId, DateOnly periodStart, DateOnly periodEnd, CancellationToken cancellationToken = default)
    {
        ValidateSettlementPeriod(periodStart, periodEnd);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var source = await LoadDriverSettlementSourceAsync(db, scope.CompanyId, driverId, periodStart, periodEnd, cancellationToken);
        var fuel = source.FuelRecords.Sum(x => x.Amount);
        var meal = source.MealExpenses.Sum(x => x.Amount);
        var freightTotal = source.Freights.Sum(x => x.Revenue);
        var netFreightTotal = freightTotal - fuel - meal;
        var provisionalSalary = netFreightTotal > 0m ? netFreightTotal * 0.10m : 0m;
        return new(source.Driver.Id, source.Driver.Name, source.Driver.PersonalId, source.Driver.BankName, source.Driver.Iban,
            periodStart, periodEnd, source.Freights, freightTotal, fuel, meal, netFreightTotal,
            provisionalSalary, provisionalSalary * 0.065m);
    }

    public async Task CreateDriverSettlementAsync(
        Guid driverId,
        DateOnly periodStart,
        DateOnly periodEnd,
        decimal fuelDeduction,
        IReadOnlyCollection<DriverSettlementDeductionInput> deductions,
        CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("liquidacoes", true, cancellationToken);
        ValidateSettlementPeriod(periodStart, periodEnd);
        if (fuelDeduction < 0m)
            throw new ErpValidationException("O desconto de combustível não pode ser negativo.");
        foreach (var deduction in deductions)
        {
            if (string.IsNullOrWhiteSpace(deduction.Description))
                throw new ErpValidationException("Indique a descrição de cada desconto.");
            if (deduction.Amount < 0m)
                throw new ErpValidationException("Os descontos não podem ter valores negativos.");
        }

        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var source = await LoadDriverSettlementSourceAsync(db, scope.CompanyId, driverId, periodStart, periodEnd, cancellationToken);
        if (source.Freights.Count == 0)
            throw new ErpValidationException("Não há fretes concluídos e ainda não liquidados para este prestador no período.");

        var freightTotal = source.Freights.Sum(x => x.Revenue);
        var mealDeduction = source.MealExpenses.Sum(x => x.Amount);
        var netFreightTotal = freightTotal - fuelDeduction - mealDeduction;
        var provisionalSalary = netFreightTotal > 0m ? netFreightTotal * 0.10m : 0m;
        var employerTax = provisionalSalary * 0.065m;
        var totalDeductions = deductions.Sum(x => x.Amount);
        var settlement = new DriverSettlement
        {
            CompanyId = scope.CompanyId,
            DriverId = source.Driver.Id,
            Reference = $"TRP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
            DriverName = source.Driver.Name,
            PersonalId = source.Driver.PersonalId,
            BankName = source.Driver.BankName,
            Iban = source.Driver.Iban,
            PeriodStart = periodStart,
            PeriodEnd = periodEnd,
            FreightTotal = freightTotal,
            FuelDeduction = fuelDeduction,
            MealDeduction = mealDeduction,
            NetFreightTotal = netFreightTotal,
            ProvisionalSalary = provisionalSalary,
            EmployerTax = employerTax,
            TotalDeductions = totalDeductions,
            NetAmount = provisionalSalary - totalDeductions,
            Status = "Pendente"
        };
        db.DriverSettlements.Add(settlement);
        foreach (var deduction in deductions)
            db.DriverSettlementDeductions.Add(new()
            {
                SettlementId = settlement.Id,
                Description = deduction.Description.Trim(),
                Reference = string.IsNullOrWhiteSpace(deduction.Reference) ? null : deduction.Reference.Trim(),
                Amount = deduction.Amount
            });
        foreach (var freight in source.Freights)
            db.DriverSettlementFreights.Add(new()
            {
                CompanyId = scope.CompanyId,
                SettlementId = settlement.Id,
                FreightId = freight.FreightId
            });
        foreach (var record in source.FuelRecords)
            record.DriverSettlementId = settlement.Id;
        foreach (var expense in source.MealExpenses)
            expense.DriverSettlementId = settlement.Id;

        AddAudit(db, scope, "Criação", "Liquidação de prestador", settlement.Id,
            $"{settlement.Reference} criada para {settlement.DriverName}; líquido {settlement.NetAmount:N2} Kz.");
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task SetDriverSettlementPaidAsync(Guid settlementId, bool isPaid, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("liquidacoes", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var settlement = await db.DriverSettlements.SingleOrDefaultAsync(
            x => x.Id == settlementId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("A liquidação já não existe.");
        if (settlement.Status == (isPaid ? "Pago" : "Pendente"))
            return;
        if (!isPaid && settlement.Status == "Pago" && !await IsCompanyOwnerAsync(db, scope.UserId, cancellationToken))
            throw new UnauthorizedAccessException("Só a administração da empresa pode reabrir uma liquidação paga.");
        settlement.Status = isPaid ? "Pago" : "Pendente";
        settlement.PaidAt = isPaid ? DateTimeOffset.UtcNow : null;
        AddAudit(db, scope, isPaid ? "Pagamento" : "Reabertura", "Liquidação de prestador", settlement.Id,
            $"{settlement.Reference} marcada como {settlement.Status}.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddDriverExpenseAsync(DriverExpense input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("combustivel", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var driver = await db.Drivers.SingleOrDefaultAsync(
            x => x.Id == input.DriverId && x.CompanyId == scope.CompanyId && x.IsExternal, cancellationToken)
            ?? throw new ErpValidationException("Seleccione um prestador externo válido.");
        if (!DriverExpenseCategories.Contains(input.Category))
            throw new ErpValidationException("Seleccione uma categoria de despesa válida.");
        if (input.Amount <= 0m)
            throw new ErpValidationException("O valor da despesa deve ser superior a zero.");
        if (input.VehicleId is Guid vehicleId && !await db.Vehicles.AnyAsync(
                x => x.Id == vehicleId && x.CompanyId == scope.CompanyId, cancellationToken))
            throw new ErpValidationException("A viatura seleccionada não pertence à empresa.");
        input.CompanyId = scope.CompanyId;
        input.Description = Required(input.Description, "A descrição da despesa é obrigatória.").Trim();
        db.DriverExpenses.Add(input);
        AddAudit(db, scope, "Criação", "Despesa de circulação", input.Id,
            $"{input.Category}: {input.Amount:N2} Kz · {driver.Name}.");
        await db.SaveChangesAsync(cancellationToken);
    }

    private static void ValidateSettlementPeriod(DateOnly periodStart, DateOnly periodEnd)
    {
        if (periodStart > periodEnd)
            throw new ErpValidationException("A data de início não pode ser posterior à data de fim.");
    }

    private static async Task<DriverSettlementSource> LoadDriverSettlementSourceAsync(
        ApplicationDbContext db,
        Guid companyId,
        Guid driverId,
        DateOnly periodStart,
        DateOnly periodEnd,
        CancellationToken cancellationToken)
    {
        var driver = await db.Drivers.AsNoTracking().SingleOrDefaultAsync(
            x => x.Id == driverId && x.CompanyId == companyId && x.IsExternal, cancellationToken)
            ?? throw new ErpValidationException("Seleccione um prestador externo válido.");
        var start = ToLocalDayStart(periodStart);
        var endExclusive = ToLocalDayStart(periodEnd.AddDays(1));
        var freights = await (
            from freight in db.Freights.AsNoTracking()
            join customer in db.Customers.AsNoTracking() on freight.CustomerId equals customer.Id
            where freight.CompanyId == companyId && freight.DriverId == driverId && freight.Status == "Encerrado"
                && freight.ClosedAt >= start && freight.ClosedAt < endExclusive
                && !db.DriverSettlementFreights.Any(link => link.CompanyId == companyId && link.FreightId == freight.Id)
            orderby freight.ClosedAt
            select new DriverSettlementFreightRow(
                freight.Id, freight.Reference, customer.Name, $"{freight.Origin} → {freight.Destination}", freight.ClosedAt, freight.Revenue))
            .ToListAsync(cancellationToken);
        var fuelRecords = await db.FuelRecords.Where(x => x.CompanyId == companyId && x.DriverId == driverId
                && x.DriverSettlementId == null && x.Date >= periodStart && x.Date <= periodEnd)
            .ToListAsync(cancellationToken);
        var mealExpenses = await db.DriverExpenses.Where(x => x.CompanyId == companyId && x.DriverId == driverId
                && x.Category == "Alimentação" && x.DriverSettlementId == null && x.Date >= periodStart && x.Date <= periodEnd)
            .ToListAsync(cancellationToken);
        return new(driver, freights, fuelRecords, mealExpenses);
    }

    private sealed record DriverSettlementSource(
        Driver Driver,
        IReadOnlyList<DriverSettlementFreightRow> Freights,
        IReadOnlyList<FuelRecord> FuelRecords,
        IReadOnlyList<DriverExpense> MealExpenses);

    public async Task AddCustomerAsync(Customer input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("crm", true, cancellationToken);
        input.Name = Required(input.Name, "O nome do cliente é obrigatório.");
        await AddRecordAsync(input, db => db.Customers.Add(input), "Cliente", input.Name, cancellationToken);
    }

    public async Task AddSupplierAsync(Supplier input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("fornecedores", true, cancellationToken);
        input.Name = Required(input.Name, "O nome do fornecedor é obrigatório.");
        await AddRecordAsync(input, db => db.Suppliers.Add(input), "Fornecedor", input.Name, cancellationToken);
    }

    public async Task AddEmployeeAsync(Employee input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("rh", true, cancellationToken);
        input.Name = Required(input.Name, "O nome do trabalhador é obrigatório.");
        await AddRecordAsync(input, db => db.Employees.Add(input), "Trabalhador", input.Name, cancellationToken);
    }

    public async Task SaveAttendanceRecordAsync(AttendanceRecord input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("presencas", true, cancellationToken);
        if (string.IsNullOrWhiteSpace(input.Month) || input.Month.Length != 7 || !DateOnly.TryParseExact(
                input.Month + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            throw new ErpValidationException("Seleccione um mês válido.");
        if (input.WorkDays < 0 || input.JustifiedAbsences < 0 || input.UnjustifiedAbsences < 0 || input.OvertimeHours < 0)
            throw new ErpValidationException("Dias, faltas e horas extraordinárias não podem ser negativos.");
        if ((input.JustifiedAbsences > 0 || input.UnjustifiedAbsences > 0) && !input.AbsenceDate.HasValue)
            throw new ErpValidationException("Indique a data da falta quando registar faltas.");

        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var employee = await db.Employees.SingleOrDefaultAsync(
            x => x.Id == input.EmployeeId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Seleccione um trabalhador válido.");
        var existing = await db.AttendanceRecords.SingleOrDefaultAsync(
            x => x.CompanyId == scope.CompanyId && x.EmployeeId == input.EmployeeId && x.Month == input.Month, cancellationToken);
        var isUpdate = existing is not null;
        if (existing is null)
        {
            input.CompanyId = scope.CompanyId;
            db.AttendanceRecords.Add(input);
            existing = input;
        }
        else
        {
            existing.WorkDays = input.WorkDays;
            existing.JustifiedAbsences = input.JustifiedAbsences;
            existing.UnjustifiedAbsences = input.UnjustifiedAbsences;
            existing.AbsenceDate = input.AbsenceDate;
            existing.OvertimeHours = input.OvertimeHours;
        }
        AddAudit(db, scope, isUpdate ? "Alteração" : "Criação", "Horas e presenças", existing.Id,
            $"{employee.Name} · {input.Month} · {input.WorkDays} dia(s) trabalhado(s).");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task CreatePayrollAsync(PayrollEntry input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("salarios", true, cancellationToken);
        ValidatePeriod(input.Period, "Seleccione um período válido para a folha.");
        if (input.BaseSalary < 0m || input.OtherEarnings < 0m)
            throw new ErpValidationException("O salário base e os outros proventos não podem ser negativos.");

        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var employee = await db.Employees.SingleOrDefaultAsync(
            x => x.Id == input.EmployeeId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Seleccione um trabalhador válido.");
        if (await db.PayrollEntries.AnyAsync(
                x => x.CompanyId == scope.CompanyId && x.EmployeeId == input.EmployeeId && x.Period == input.Period,
                cancellationToken))
            throw new ErpValidationException("Já existe uma folha processada para este trabalhador e período.");

        var deductions = await db.EmployeeDeductions.Where(x =>
                x.CompanyId == scope.CompanyId && x.EmployeeId == input.EmployeeId &&
                x.Status == "Activa" && x.StartPeriod.CompareTo(input.Period) <= 0 &&
                x.RemainingBalance > 0m && x.MonthlyAmount > 0m)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
        var totalDeductions = deductions.Sum(x => Math.Min(x.MonthlyAmount, x.RemainingBalance));
        var grossSalary = input.BaseSalary + input.OtherEarnings;
        if (totalDeductions > grossSalary)
            throw new ErpValidationException("Os descontos activos excedem os proventos da folha. Ajuste os descontos antes de processar.");

        input.CompanyId = scope.CompanyId;
        input.Deductions = totalDeductions;
        input.NetSalary = grossSalary - totalDeductions;
        input.Status = "Processada";
        input.PaidAt = null;
        db.PayrollEntries.Add(input);
        foreach (var deduction in deductions)
        {
            var amount = Math.Min(deduction.MonthlyAmount, deduction.RemainingBalance);
            db.PayrollDeductionApplications.Add(new PayrollDeductionApplication
            {
                CompanyId = scope.CompanyId,
                PayrollEntryId = input.Id,
                DeductionId = deduction.Id,
                Amount = amount
            });
            deduction.RemainingBalance -= amount;
            if (deduction.RemainingBalance == 0m)
                deduction.Status = "Concluída";
        }
        AddAudit(db, scope, "Processamento", "Folha salarial", input.Id,
            $"{employee.Name} · {input.Period} · líquido {input.NetSalary:N2} Kz.");
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task SetPayrollPaidAsync(Guid payrollEntryId, bool isPaid, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("salarios", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var entry = await db.PayrollEntries.SingleOrDefaultAsync(
            x => x.Id == payrollEntryId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Folha salarial não encontrada.");
        entry.Status = isPaid ? "Paga" : "Processada";
        entry.PaidAt = isPaid ? DateTimeOffset.UtcNow : null;
        AddAudit(db, scope, isPaid ? "Pagamento" : "Reabertura", "Folha salarial", entry.Id,
            $"{entry.Period} · {entry.NetSalary:N2} Kz.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddEmployeeAllowanceAsync(EmployeeAllowance input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("subsídios", true, cancellationToken);
        if (input.Type is not ("Férias" or "Natal"))
            throw new ErpValidationException("Seleccione férias ou subsídio de Natal.");
        ValidatePeriod(input.Period, "Seleccione um período válido para o subsídio.");
        if (input.Amount <= 0m)
            throw new ErpValidationException("O valor do subsídio deve ser positivo.");

        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var employee = await db.Employees.SingleOrDefaultAsync(
            x => x.Id == input.EmployeeId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Seleccione um trabalhador válido.");
        if (await db.EmployeeAllowances.AnyAsync(
                x => x.CompanyId == scope.CompanyId && x.EmployeeId == input.EmployeeId &&
                     x.Type == input.Type && x.Period == input.Period, cancellationToken))
            throw new ErpValidationException("Já existe um subsídio deste tipo para o trabalhador e período.");
        input.CompanyId = scope.CompanyId;
        input.Status = "Pendente";
        input.PaidAt = null;
        db.EmployeeAllowances.Add(input);
        AddAudit(db, scope, "Criação", "Subsídio", input.Id,
            $"{employee.Name} · {input.Type} · {input.Period} · {input.Amount:N2} Kz.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task SetEmployeeAllowancePaidAsync(Guid allowanceId, bool isPaid, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("subsídios", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var allowance = await db.EmployeeAllowances.SingleOrDefaultAsync(
            x => x.Id == allowanceId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Subsídio não encontrado.");
        allowance.Status = isPaid ? "Pago" : "Pendente";
        allowance.PaidAt = isPaid ? DateTimeOffset.UtcNow : null;
        AddAudit(db, scope, isPaid ? "Pagamento" : "Reabertura", "Subsídio", allowance.Id,
            $"{allowance.Type} · {allowance.Period} · {allowance.Amount:N2} Kz.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddVacationRecordAsync(VacationRecord input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("ferias", true, cancellationToken);
        if (input.EndDate < input.StartDate)
            throw new ErpValidationException("O fim das férias não pode anteceder o início.");
        var expectedDays = input.EndDate.DayNumber - input.StartDate.DayNumber + 1;
        if (input.Days != expectedDays)
            throw new ErpValidationException("Os dias de férias devem corresponder ao intervalo indicado.");

        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var employee = await db.Employees.SingleOrDefaultAsync(
            x => x.Id == input.EmployeeId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Seleccione um trabalhador válido.");
        input.CompanyId = scope.CompanyId;
        input.Status = "Planeada";
        db.VacationRecords.Add(input);
        AddAudit(db, scope, "Criação", "Férias", input.Id,
            $"{employee.Name} · {input.StartDate:d} a {input.EndDate:d} · {input.Days} dia(s).");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task SetVacationStatusAsync(Guid vacationId, string status, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("ferias", true, cancellationToken);
        if (status is not ("Planeada" or "Aprovada" or "Concluída"))
            throw new ErpValidationException("Estado de férias inválido.");
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var vacation = await db.VacationRecords.SingleOrDefaultAsync(
            x => x.Id == vacationId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Registo de férias não encontrado.");
        vacation.Status = status;
        AddAudit(db, scope, "Alteração", "Férias", vacation.Id, $"Estado alterado para {status}.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddEmployeeDeductionAsync(EmployeeDeduction input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("descontos", true, cancellationToken);
        ValidatePeriod(input.StartPeriod, "Seleccione um período válido para iniciar o desconto.");
        if (string.IsNullOrWhiteSpace(input.Description))
            throw new ErpValidationException("Indique a descrição do desconto.");
        if (input.OriginalAmount <= 0m || input.MonthlyAmount <= 0m)
            throw new ErpValidationException("O valor original e o desconto mensal devem ser positivos.");
        if (input.MonthlyAmount > input.OriginalAmount)
            throw new ErpValidationException("O desconto mensal não pode exceder o valor original.");

        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var employee = await db.Employees.SingleOrDefaultAsync(
            x => x.Id == input.EmployeeId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Seleccione um trabalhador válido.");
        input.CompanyId = scope.CompanyId;
        input.Description = Required(input.Description, "Indique a descrição do desconto.");
        input.RemainingBalance = input.OriginalAmount;
        input.Status = "Activa";
        db.EmployeeDeductions.Add(input);
        AddAudit(db, scope, "Criação", "Desconto", input.Id,
            $"{employee.Name} · {input.Description} · saldo {input.OriginalAmount:N2} Kz.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddDriverAsync(Driver input, CancellationToken cancellationToken = default) =>
        await AddDriverCoreAsync(input, cancellationToken);

    private async Task AddDriverCoreAsync(Driver input, CancellationToken cancellationToken)
    {
        await EnsureModulePermissionAsync("rh", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        input.CompanyId = scope.CompanyId;
        input.Name = Required(input.Name, "O nome do motorista é obrigatório.");
        if (input.IsExternal && input.EmployeeId.HasValue)
            throw new ErpValidationException("Um prestador externo não pode ser associado a um trabalhador interno.");
        if (!input.IsExternal && input.EmployeeId.HasValue
            && !await db.Employees.AnyAsync(x => x.Id == input.EmployeeId && x.CompanyId == scope.CompanyId, cancellationToken))
            throw new ErpValidationException("O trabalhador seleccionado não pertence à empresa.");
        db.Drivers.Add(input);
        AddAudit(db, scope, "Criação", "Motorista", input.Id, $"{input.Name} registado.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddVehicleAsync(Vehicle input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("frota", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        input.CompanyId = scope.CompanyId;
        input.Registration = Required(input.Registration, "A matrícula é obrigatória.").ToUpperInvariant();
        input.Type = Required(input.Type, "O tipo de viatura é obrigatório.");
        if (await db.Vehicles.AnyAsync(x => x.CompanyId == scope.CompanyId && x.Registration == input.Registration, cancellationToken))
            throw new ErpValidationException("Já existe uma viatura com esta matrícula.");
        db.Vehicles.Add(input);
        AddAudit(db, scope, "Criação", "Viatura", input.Id, $"Viatura {input.Registration} registada.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddFreightAsync(Freight input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("transportes", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        if (!await db.Customers.AnyAsync(x => x.Id == input.CustomerId && x.CompanyId == scope.CompanyId, cancellationToken))
            throw new ErpValidationException("Seleccione um cliente válido.");
        if (input.FreightRouteId is Guid routeId)
        {
            var route = await db.FreightRoutes.SingleOrDefaultAsync(x =>
                x.Id == routeId && x.CompanyId == scope.CompanyId && x.CustomerId == input.CustomerId && x.IsActive, cancellationToken)
                ?? throw new ErpValidationException("Seleccione uma rota activa do cliente escolhido.");
            input.Origin = route.LoadLocation;
            input.Destination = route.UnloadLocation;
            input.CargoDescription = route.CargoType;
            input.Revenue = route.FreightPrice;
            input.DriverBonus = route.InternalDriverBonus;
        }
        else
        {
            input.DriverBonus = 0m;
        }
        input.CompanyId = scope.CompanyId;
        input.Reference = Required(input.Reference, "A referência do frete é obrigatória.").Trim();
        input.Origin = Required(input.Origin, "A origem é obrigatória.");
        input.Destination = Required(input.Destination, "O destino é obrigatório.");
        input.CargoDescription = Required(input.CargoDescription, "Descreva a mercadoria.");
        if (input.Revenue < 0)
            throw new ErpValidationException("O valor do serviço não pode ser negativo.");
        if (await db.Freights.AnyAsync(x => x.CompanyId == scope.CompanyId && x.Reference == input.Reference, cancellationToken))
            throw new ErpValidationException("Esta referência de frete já existe.");
        input.Status = FreightFlow[0];
        db.Freights.Add(input);
        AddAudit(db, scope, "Criação", "Frete", input.Id, $"Frete {input.Reference} solicitado.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddFreightRouteAsync(FreightRoute input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("rotas", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await ValidateFreightRouteAsync(db, scope.CompanyId, input, cancellationToken);
        input.CompanyId = scope.CompanyId;
        NormalizeFreightRoute(input);
        db.FreightRoutes.Add(input);
        AddAudit(db, scope, "Criação", "Rota", input.Id, $"Rota {input.Itinerary} registada para {input.TripType}.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateFreightRouteAsync(Guid routeId, FreightRoute input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("rotas", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var route = await db.FreightRoutes.SingleOrDefaultAsync(x => x.Id == routeId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("A rota já não existe.");
        await ValidateFreightRouteAsync(db, scope.CompanyId, input, cancellationToken);
        NormalizeFreightRoute(input);
        route.CustomerId = input.CustomerId;
        route.TripType = input.TripType;
        route.CargoType = input.CargoType;
        route.LoadLocation = input.LoadLocation;
        route.UnloadLocation = input.UnloadLocation;
        route.ReturnLocation = input.ReturnLocation;
        route.Itinerary = input.Itinerary;
        route.DistanceOutKm = input.DistanceOutKm;
        route.DistanceReturnKm = input.DistanceReturnKm;
        route.FreightPrice = input.FreightPrice;
        route.InternalDriverBonus = input.InternalDriverBonus;
        route.IsActive = input.IsActive;
        route.Notes = input.Notes;
        AddAudit(db, scope, "Alteração", "Rota", route.Id, $"Rota {route.Itinerary} actualizada.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteFreightRouteAsync(Guid routeId, CancellationToken cancellationToken = default)
    {
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        if (!await IsCompanyOwnerAsync(db, scope.UserId, cancellationToken))
            throw new UnauthorizedAccessException("Só a administração da empresa pode eliminar rotas.");
        var route = await db.FreightRoutes.SingleOrDefaultAsync(x => x.Id == routeId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("A rota já não existe.");
        if (await db.Freights.AnyAsync(x => x.CompanyId == scope.CompanyId && x.FreightRouteId == routeId, cancellationToken))
            throw new ErpValidationException("Esta rota já foi utilizada num frete e não pode ser eliminada. Desactive-a para impedir novas utilizações.");
        db.FreightRoutes.Remove(route);
        AddAudit(db, scope, "Eliminação", "Rota", route.Id, $"Rota {route.Itinerary} eliminada.");
        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task ValidateFreightRouteAsync(ApplicationDbContext db, Guid companyId, FreightRoute input, CancellationToken cancellationToken)
    {
        if (!await db.Customers.AnyAsync(x => x.Id == input.CustomerId && x.CompanyId == companyId, cancellationToken))
            throw new ErpValidationException("Seleccione um cliente válido para a rota.");
        if (input.TripType is not ("INTERPROVINCIAL" or "INTERNO"))
            throw new ErpValidationException("Seleccione um tipo de trajecto válido.");
        if (input.DistanceOutKm < 0 || input.DistanceReturnKm < 0 || input.FreightPrice < 0 || input.InternalDriverBonus < 0)
            throw new ErpValidationException("Distâncias, preço e prémio não podem ser negativos.");
    }

    private static void NormalizeFreightRoute(FreightRoute route)
    {
        route.CargoType = Required(route.CargoType, "O tipo de carga é obrigatório.").Trim();
        route.LoadLocation = Required(route.LoadLocation, "O local de carga é obrigatório.").Trim();
        route.UnloadLocation = Required(route.UnloadLocation, "O local de descarga é obrigatório.").Trim();
        route.Itinerary = Required(route.Itinerary, "O itinerário é obrigatório.").Trim();
        route.ReturnLocation = string.IsNullOrWhiteSpace(route.ReturnLocation) ? null : route.ReturnLocation.Trim();
        route.Notes = string.IsNullOrWhiteSpace(route.Notes) ? null : route.Notes.Trim();
    }

    public async Task PlanFreightAsync(Guid freightId, Guid vehicleId, Guid driverId, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("transportes", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var freight = await db.Freights.SingleOrDefaultAsync(x => x.Id == freightId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("O frete já não existe.");
        if (freight.Status != "Solicitado")
            throw new ErpValidationException("Só é possível planear um frete solicitado.");
        var vehicle = await db.Vehicles.SingleOrDefaultAsync(x => x.Id == vehicleId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Seleccione uma viatura válida.");
        if (!vehicle.IsOperational || vehicle.InMaintenance)
            throw new ErpValidationException("A viatura não está disponível para atribuição.");
        var driver = await db.Drivers.SingleOrDefaultAsync(x => x.Id == driverId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Seleccione um motorista válido.");
        var company = await db.Companies.SingleAsync(x => x.Id == scope.CompanyId, cancellationToken);
        if (!driver.IsAvailable || (company.BlockExpiredDriverLicence && driver.LicenceExpiresOn < DateOnly.FromDateTime(DateTime.UtcNow)))
            throw new ErpValidationException("O motorista não está disponível segundo as restrições configuradas.");
        freight.VehicleId = vehicle.Id;
        freight.DriverId = driver.Id;
        freight.Status = FreightFlow[1];
        AddAudit(db, scope, "Planeamento", "Frete", freight.Id, $"Frete {freight.Reference} atribuído a {vehicle.Registration} e {driver.Name}.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AdvanceFreightAsync(Guid freightId, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("transportes", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var freight = await db.Freights.SingleOrDefaultAsync(x => x.Id == freightId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("O frete já não existe.");
        var index = Array.IndexOf(FreightFlow, freight.Status);
        if (index < 1 || index >= FreightFlow.Length - 1)
            throw new ErpValidationException("O frete tem de estar planeado ou em execução para avançar.");
        var company = await db.Companies.SingleAsync(x => x.Id == scope.CompanyId, cancellationToken);
        var next = FreightFlow[index + 1];
        if (next == "Encerrado" && company.RequireDeliveryProof && !freight.HasDeliveryProof)
            throw new ErpValidationException("Anexe o comprovativo de entrega antes de registar a entrega.");
        freight.Status = next;
        if (next == "Encerrado")
            freight.ClosedAt = DateTimeOffset.UtcNow;
        AddAudit(db, scope, "Alteração de estado", "Frete", freight.Id, $"Frete {freight.Reference}: {next}.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddWarehouseItemAsync(WarehouseItem input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("armazem", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        input.CompanyId = scope.CompanyId;
        input.Sku = Required(input.Sku, "O SKU é obrigatório.").Trim().ToUpperInvariant();
        input.Name = Required(input.Name, "O nome do artigo é obrigatório.");
        input.Unit = Required(input.Unit, "A unidade é obrigatória.");
        if (input.MinimumQuantity < 0 || input.UnitCost < 0)
            throw new ErpValidationException("O stock mínimo e o custo não podem ser negativos.");
        if (input.QuantityOnHand < 0)
            throw new ErpValidationException("O stock inicial não pode ser negativo.");
        if (await db.WarehouseItems.AnyAsync(x => x.CompanyId == scope.CompanyId && x.Sku == input.Sku, cancellationToken))
            throw new ErpValidationException("Já existe um artigo com este SKU.");
        db.WarehouseItems.Add(input);
        if (input.QuantityOnHand > 0)
        {
            db.StockMovements.Add(new StockMovement
            {
                CompanyId = scope.CompanyId,
                ItemId = input.Id,
                Quantity = input.QuantityOnHand,
                Direction = "Entrada",
                Reason = "Stock inicial de abertura",
                UserId = scope.UserId
            });
        }
        AddAudit(db, scope, "Criação", "Artigo", input.Id, $"Artigo {input.Sku} criado.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task MoveStockAsync(Guid itemId, decimal quantity, bool receive, string reason, Guid? workOrderId = null, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("armazem", true, cancellationToken);
        if (quantity <= 0)
            throw new ErpValidationException("A quantidade tem de ser superior a zero.");
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var item = await db.WarehouseItems.SingleOrDefaultAsync(x => x.Id == itemId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("O artigo já não existe.");
        if (!receive && item.QuantityOnHand < quantity)
            throw new ErpValidationException("A saída excede o stock disponível.");
        WorkOrder? order = null;
        if (workOrderId.HasValue)
        {
            order = await db.WorkOrders.SingleOrDefaultAsync(x => x.Id == workOrderId && x.CompanyId == scope.CompanyId, cancellationToken)
                ?? throw new ErpValidationException("A ordem de trabalho já não existe.");
            if (order.Status == "Concluída")
                throw new ErpValidationException("Não pode consumir peças numa ordem concluída.");
        }

        item.QuantityOnHand += receive ? quantity : -quantity;
        if (order is not null && !receive)
            order.Cost += item.UnitCost * quantity;
        db.StockMovements.Add(new StockMovement
        {
            CompanyId = scope.CompanyId,
            ItemId = item.Id,
            Quantity = quantity,
            Direction = receive ? "Entrada" : "Saída",
            Reason = Required(reason, "Indique a origem do movimento."),
            WorkOrderId = workOrderId,
            UserId = scope.UserId
        });
        AddAudit(db, scope, receive ? "Entrada de stock" : "Saída de stock", "Artigo", item.Id,
            $"{quantity:0.##} {item.Unit} — {reason}.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task OpenWorkOrderAsync(WorkOrder input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("manutencao", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var vehicle = await db.Vehicles.SingleOrDefaultAsync(x => x.Id == input.VehicleId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Seleccione uma viatura válida.");
        if (vehicle.InMaintenance)
            throw new ErpValidationException("A viatura já está em manutenção.");
        input.CompanyId = scope.CompanyId;
        input.Description = Required(input.Description, "Descreva o trabalho necessário.");
        input.Status = "Aberta";
        input.StartedAt = DateTimeOffset.UtcNow;
        vehicle.InMaintenance = true;
        db.WorkOrders.Add(input);
        AddAudit(db, scope, "Abertura", "Ordem de manutenção", input.Id, $"Ordem aberta para {vehicle.Registration}.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task CompleteWorkOrderAsync(Guid id, string executionNotes, decimal cost, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("manutencao", true, cancellationToken);
        if (cost < 0)
            throw new ErpValidationException("O custo não pode ser negativo.");
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var order = await db.WorkOrders.SingleOrDefaultAsync(x => x.Id == id && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("A ordem de trabalho já não existe.");
        if (order.Status == "Concluída")
            throw new ErpValidationException("A ordem já está concluída.");
        order.ExecutionNotes = Required(executionNotes, "Registe o trabalho executado.");
        order.Cost += cost;
        order.Status = "Concluída";
        order.ReturnedAt = DateTimeOffset.UtcNow;
        order.CompletedAt = DateTimeOffset.UtcNow;
        var hasOpenOrders = await db.WorkOrders.AnyAsync(x => x.CompanyId == scope.CompanyId && x.VehicleId == order.VehicleId
            && x.Id != order.Id && x.Status != "Concluída", cancellationToken);
        if (!hasOpenOrders)
        {
            var vehicle = await db.Vehicles.SingleAsync(x => x.Id == order.VehicleId && x.CompanyId == scope.CompanyId, cancellationToken);
            vehicle.InMaintenance = false;
        }
        AddAudit(db, scope, "Conclusão", "Ordem de manutenção", order.Id, "Execução e custos registados.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddFuelRecordAsync(FuelRecord input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("combustivel", true, cancellationToken);
        if (input.QuantityLitres <= 0 || input.Amount <= 0)
            throw new ErpValidationException("A quantidade e o custo do abastecimento têm de ser superiores a zero.");
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var vehicle = await db.Vehicles.SingleOrDefaultAsync(x => x.Id == input.VehicleId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Seleccione uma viatura válida.");
        if (input.OdometerKm.HasValue)
        {
            if (input.OdometerKm.Value < vehicle.OdometerKm)
                throw new ErpValidationException("A quilometragem não pode ser inferior à última leitura.");
            vehicle.OdometerKm = input.OdometerKm.Value;
        }
        if (input.DriverId.HasValue && !await db.Drivers.AnyAsync(x => x.Id == input.DriverId && x.CompanyId == scope.CompanyId, cancellationToken))
            throw new ErpValidationException("O motorista indicado não existe.");
        input.CompanyId = scope.CompanyId;
        db.FuelRecords.Add(input);
        AddAudit(db, scope, "Abastecimento", "Viatura", vehicle.Id, $"{input.QuantityLitres:0.##} L registados para {vehicle.Registration}.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddPurchaseAsync(PurchaseRequest input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("compras", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        if (!await db.Suppliers.AnyAsync(x => x.Id == input.SupplierId && x.CompanyId == scope.CompanyId, cancellationToken))
            throw new ErpValidationException("Seleccione um fornecedor válido.");
        input.CompanyId = scope.CompanyId;
        input.Description = Required(input.Description, "A descrição da compra é obrigatória.");
        if (input.Amount <= 0 || input.Quantity < 0)
            throw new ErpValidationException("O valor da compra tem de ser superior a zero.");
        if (input.ItemId.HasValue && input.Quantity <= 0)
            throw new ErpValidationException("Uma compra de artigo de stock tem de indicar uma quantidade superior a zero.");
        if (input.ItemId.HasValue && !await db.WarehouseItems.AnyAsync(x => x.Id == input.ItemId && x.CompanyId == scope.CompanyId, cancellationToken))
            throw new ErpValidationException("O artigo indicado não existe.");
        input.Status = "Pendente";
        db.PurchaseRequests.Add(input);
        AddAudit(db, scope, "Requisição", "Compra", input.Id, $"Requisição criada: {input.Description}.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task ApprovePurchaseAsync(Guid id, bool receive, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("compras", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var request = await db.PurchaseRequests.SingleOrDefaultAsync(x => x.Id == id && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("A requisição já não existe.");
        if (receive && request.Status != "Aprovada")
            throw new ErpValidationException("A requisição tem de estar aprovada antes de ser recebida.");
        if (!receive && request.Status != "Pendente")
            throw new ErpValidationException("Só é possível aprovar uma requisição pendente.");
        request.Status = receive ? "Recebida" : "Aprovada";
        if (receive && request.ItemId.HasValue)
        {
            var item = await db.WarehouseItems.SingleAsync(x => x.Id == request.ItemId && x.CompanyId == scope.CompanyId, cancellationToken);
            item.QuantityOnHand += request.Quantity;
            db.StockMovements.Add(new StockMovement
            {
                CompanyId = scope.CompanyId,
                ItemId = item.Id,
                Quantity = request.Quantity,
                Direction = "Entrada",
                Reason = $"Recepção da requisição {request.Id:N}",
                UserId = scope.UserId
            });
        }
        AddAudit(db, scope, receive ? "Recepção" : "Aprovação", "Compra", request.Id, request.Description);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<Invoice> CreateInvoiceAsync(IReadOnlyCollection<Guid> freightIds, DateOnly dueOn, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("financas", true, cancellationToken);
        if (freightIds.Count == 0)
            throw new ErpValidationException("Seleccione pelo menos um frete encerrado.");
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var ids = freightIds.Distinct().ToArray();
        var freights = await db.Freights.Where(x => x.CompanyId == scope.CompanyId && ids.Contains(x.Id)).ToListAsync(cancellationToken);
        if (freights.Count != ids.Length || freights.Any(x => x.Status != "Encerrado"))
            throw new ErpValidationException("Só podem ser facturados fretes encerrados da empresa.");
        if (await db.InvoiceLines.AnyAsync(x => ids.Contains(x.FreightId), cancellationToken))
            throw new ErpValidationException("Um ou mais fretes seleccionados já estão associados a uma factura.");
        if (freights.Select(x => x.CustomerId).Distinct().Count() != 1)
            throw new ErpValidationException("Uma factura só pode agrupar fretes do mesmo cliente.");
        var invoice = new Invoice
        {
            CompanyId = scope.CompanyId,
            Reference = $"FT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..20].ToUpperInvariant(),
            CustomerId = freights[0].CustomerId,
            Amount = freights.Sum(x => x.Revenue),
            DueOn = dueOn,
            Status = "Rascunho",
            Lines = freights.Select(x => new InvoiceLine { FreightId = x.Id, Amount = x.Revenue }).ToList()
        };
        db.Invoices.Add(invoice);
        AddAudit(db, scope, "Criação", "Factura", invoice.Id, $"Factura de {freights.Count} frete(s) preparada.");
        await db.SaveChangesAsync(cancellationToken);
        return invoice;
    }

    public async Task ConfirmInvoiceAsync(Guid invoiceId, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("financas", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var company = await db.Companies.SingleAsync(x => x.Id == scope.CompanyId, cancellationToken);
        var invoice = await db.Invoices.SingleOrDefaultAsync(x => x.Id == invoiceId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("A factura já não existe.");
        if (invoice.Status != "Rascunho")
            throw new ErpValidationException("A factura já foi confirmada e não pode ser alterada directamente.");
        if (string.IsNullOrWhiteSpace(company.ReceivablesAccount) || string.IsNullOrWhiteSpace(company.RevenueAccount))
            throw new ErpValidationException("Configure as contas de clientes e de proveitos antes de confirmar facturas.");
        if (invoice.Amount <= 0)
            throw new ErpValidationException("Uma factura tem de ter um valor superior a zero.");
        invoice.Status = "Confirmada";
        db.JournalEntries.Add(new JournalEntry
        {
            CompanyId = scope.CompanyId,
            Description = $"Factura {invoice.Reference}",
            DebitAccount = company.ReceivablesAccount,
            CreditAccount = company.RevenueAccount,
            Amount = invoice.Amount,
            OriginType = "Factura",
            OriginId = invoice.Id,
            UserId = scope.UserId,
            EntryDate = DateOnly.FromDateTime(DateTime.Today)
        });
        AddAudit(db, scope, "Confirmação", "Factura", invoice.Id, "Factura confirmada e lançamento equilibrado criado.");
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task RecordPaymentAsync(Guid invoiceId, decimal amount, DateOnly date, string reference, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("financas", true, cancellationToken);
        if (amount <= 0)
            throw new ErpValidationException("O recebimento tem de ser superior a zero.");
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var company = await db.Companies.SingleAsync(x => x.Id == scope.CompanyId, cancellationToken);
        var invoice = await db.Invoices.SingleOrDefaultAsync(x => x.Id == invoiceId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("A factura já não existe.");
        if (invoice.Status != "Confirmada")
            throw new ErpValidationException("Só é possível receber uma factura confirmada.");
        if (amount > invoice.Amount - invoice.AmountPaid)
            throw new ErpValidationException("O recebimento excede o saldo em aberto.");
        if (string.IsNullOrWhiteSpace(company.CashAccount) || string.IsNullOrWhiteSpace(company.ReceivablesAccount))
            throw new ErpValidationException("Configure as contas de tesouraria e de clientes antes de registar recebimentos.");
        var payment = new Payment
        {
            CompanyId = scope.CompanyId,
            InvoiceId = invoice.Id,
            Amount = amount,
            Date = date,
            Reference = Required(reference, "A referência do recebimento é obrigatória.")
        };
        invoice.AmountPaid += amount;
        db.Payments.Add(payment);
        db.JournalEntries.Add(new JournalEntry
        {
            CompanyId = scope.CompanyId,
            Description = $"Recebimento {payment.Reference} — factura {invoice.Reference}",
            DebitAccount = company.CashAccount,
            CreditAccount = company.ReceivablesAccount,
            Amount = amount,
            OriginType = "Recebimento",
            OriginId = payment.Id,
            UserId = scope.UserId,
            EntryDate = date
        });
        if (invoice.AmountPaid == invoice.Amount)
            invoice.Status = "Liquidada";
        AddAudit(db, scope, "Recebimento", "Factura", invoice.Id, $"{amount:0.00} {company.Currency} recebidos.");
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task AddJournalEntryAsync(JournalEntry input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("contabilidade", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        input.CompanyId = scope.CompanyId;
        input.Description = Required(input.Description, "A descrição do lançamento é obrigatória.");
        input.DebitAccount = Required(input.DebitAccount, "A conta de débito é obrigatória.");
        input.CreditAccount = Required(input.CreditAccount, "A conta de crédito é obrigatória.");
        if (input.Amount <= 0)
            throw new ErpValidationException("O lançamento tem de ter um valor superior a zero.");
        input.OriginType = "Manual";
        input.UserId = scope.UserId;
        input.EntryDate = input.EntryDate == default ? DateOnly.FromDateTime(DateTime.Today) : input.EntryDate;
        db.JournalEntries.Add(input);
        AddAudit(db, scope, "Lançamento manual", "Contabilidade", input.Id, input.Description);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAccountingSettingsAsync(string? receivablesAccount, string? revenueAccount, string? cashAccount, string? payablesAccount, string? expenseAccount, bool requireDeliveryProof, bool blockExpiredDriverLicence, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("contabilidade", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var company = await db.Companies.SingleAsync(x => x.Id == scope.CompanyId, cancellationToken);
        company.ReceivablesAccount = Normalize(receivablesAccount);
        company.RevenueAccount = Normalize(revenueAccount);
        company.CashAccount = Normalize(cashAccount);
        company.PayablesAccount = Normalize(payablesAccount);
        company.ExpenseAccount = Normalize(expenseAccount);
        company.RequireDeliveryProof = requireDeliveryProof;
        company.BlockExpiredDriverLicence = blockExpiredDriverLicence;
        AddAudit(db, scope, "Configuração", "Contabilidade", company.Id, "Mapeamento contabilístico actualizado.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddDocumentAsync(ErpDocument input, IBrowserFile file, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("documentos", true, cancellationToken);
        if (file.Size <= 0 || file.Size > MaxDocumentSize)
            throw new ErpValidationException("O ficheiro tem de ter entre 1 byte e 20 MB.");
        var extension = Path.GetExtension(file.Name);
        if (!AllowedDocumentExtensions.Contains(extension))
            throw new ErpValidationException("O formato do ficheiro não é permitido.");
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        input.CompanyId = scope.CompanyId;
        input.Name = Required(input.Name, "O nome do documento é obrigatório.");
        input.DocumentType = Required(input.DocumentType, "Indique o tipo de documento.");
        input.EntityType = Required(input.EntityType, "Seleccione a entidade associada.");
        var belongsToCompany = input.EntityType switch
        {
            "Cliente" => await db.Customers.AnyAsync(x => x.Id == input.EntityId && x.CompanyId == scope.CompanyId, cancellationToken),
            "Fornecedor" => await db.Suppliers.AnyAsync(x => x.Id == input.EntityId && x.CompanyId == scope.CompanyId, cancellationToken),
            "Trabalhador" => await db.Employees.AnyAsync(x => x.Id == input.EntityId && x.CompanyId == scope.CompanyId, cancellationToken),
            "Motorista" => await db.Drivers.AnyAsync(x => x.Id == input.EntityId && x.CompanyId == scope.CompanyId, cancellationToken),
            "Viatura" => await db.Vehicles.AnyAsync(x => x.Id == input.EntityId && x.CompanyId == scope.CompanyId, cancellationToken),
            "Frete" => await db.Freights.AnyAsync(x => x.Id == input.EntityId && x.CompanyId == scope.CompanyId, cancellationToken),
            "Manutenção" => await db.WorkOrders.AnyAsync(x => x.Id == input.EntityId && x.CompanyId == scope.CompanyId, cancellationToken),
            "Factura" => await db.Invoices.AnyAsync(x => x.Id == input.EntityId && x.CompanyId == scope.CompanyId, cancellationToken),
            _ => false
        };
        if (!belongsToCompany)
            throw new ErpValidationException("O documento tem de estar associado a um registo existente da empresa.");
        if (input.EntityType == "Frete" && input.DocumentType.Contains("comprovativo de entrega", StringComparison.OrdinalIgnoreCase))
        {
            var freight = await db.Freights.SingleAsync(x => x.Id == input.EntityId && x.CompanyId == scope.CompanyId, cancellationToken);
            if (freight.Status == "Encerrado")
                throw new ErpValidationException("Não pode alterar a evidência de um frete encerrado.");
            freight.HasDeliveryProof = true;
        }
        await using var fileContent = file.OpenReadStream(MaxDocumentSize, cancellationToken);
        var storageKey = await documentStorage.SaveAsync(scope.CompanyId, input.Id, extension, fileContent, cancellationToken);
        input.UploadedFileName = Path.GetFileName(file.Name.Replace('\\', '/'));
        input.StorageKey = storageKey;
        input.SizeBytes = file.Size;
        db.ErpDocuments.Add(input);
        AddAudit(db, scope, "Documento", input.EntityType, input.EntityId, $"Documento associado: {input.Name}.");
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await documentStorage.DeleteAsync(storageKey, CancellationToken.None);
            throw;
        }
    }

    public async Task<DocumentDownload?> GetDocumentDownloadAsync(Guid documentId, string userId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException("Inicie sessão para descarregar documentos.");
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var companyId = await db.Users.AsNoTracking().Where(x => x.Id == userId)
            .Select(x => x.CompanyId).SingleOrDefaultAsync(cancellationToken);
        if (!companyId.HasValue)
            return null;
        var document = await db.ErpDocuments.AsNoTracking().SingleOrDefaultAsync(
            x => x.Id == documentId && x.CompanyId == companyId.Value, cancellationToken);
        if (document?.StorageKey is null)
            return null;
        var content = await documentStorage.OpenReadAsync(document.StorageKey, cancellationToken);
        return new(content, document.UploadedFileName);
    }

    public async Task<IReadOnlyList<(string Id, string Email)>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        if (!await IsCompanyOwnerAsync(db, scope.UserId, cancellationToken))
            throw new UnauthorizedAccessException("Só a administração da empresa pode consultar os utilizadores.");
        return await db.Users.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId)
            .OrderBy(x => x.Email).Select(x => new ValueTuple<string, string>(x.Id, x.Email!)).ToListAsync(cancellationToken);
    }

    public async Task<bool> CanManageUsersAsync(CancellationToken cancellationToken = default)
    {
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await IsCompanyOwnerAsync(db, scope.UserId, cancellationToken);
    }

    private static Task<bool> IsCompanyOwnerAsync(ApplicationDbContext db, string userId, CancellationToken cancellationToken) =>
        db.Users.AsNoTracking().AnyAsync(x => x.Id == userId && x.IsCompanyOwner, cancellationToken);

    private async Task AddRecordAsync<T>(T record, Action<ApplicationDbContext> add, string entityType, string description, CancellationToken cancellationToken)
        where T : CompanyRecord
    {
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        record.CompanyId = scope.CompanyId;
        add(db);
        AddAudit(db, scope, "Criação", entityType, record.Id, $"{entityType} registado: {description}.");
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<Scope> GetScopeAsync(CancellationToken cancellationToken)
    {
        var state = await authenticationStateProvider.GetAuthenticationStateAsync();
        var userId = state.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId) || state.User.Identity?.IsAuthenticated != true)
            throw new UnauthorizedAccessException("Inicie sessão para aceder aos dados da empresa.");
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var companyId = await db.Users.AsNoTracking().Where(x => x.Id == userId).Select(x => x.CompanyId).SingleOrDefaultAsync(cancellationToken);
        if (companyId is null)
            throw new ErpValidationException("A conta ainda não está associada a uma empresa.");
        return new(companyId.Value, userId);
    }

    private static void AddAudit(ApplicationDbContext db, Scope scope, string action, string entityType, Guid entityId, string summary) =>
        db.AuditRecords.Add(new AuditRecord
        {
            CompanyId = scope.CompanyId,
            UserId = scope.UserId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Summary = summary
        });

    private static string Required(string? value, string message) =>
        string.IsNullOrWhiteSpace(value) ? throw new ErpValidationException(message) : value.Trim();

    private static void ValidatePeriod(string? period, string message)
    {
        if (string.IsNullOrWhiteSpace(period) || period.Length != 7 || !DateOnly.TryParseExact(
                period + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            throw new ErpValidationException(message);
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private sealed record Scope(Guid CompanyId, string UserId);
}
