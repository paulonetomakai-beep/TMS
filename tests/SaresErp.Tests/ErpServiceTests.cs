using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SaresErp.Data;

namespace SaresErp.Tests;

[TestClass]
public sealed class ErpServiceTests
{
    private SqliteConnection? connection;
    private TestDbContextFactory contextFactory = null!;
    private ErpService service = null!;
    private readonly Guid companyId = Guid.NewGuid();
    private const string UserId = "test-owner";

    [TestInitialize]
    public async Task InitializeAsync()
    {
        connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options;
        contextFactory = new TestDbContextFactory(options);
        await using (var db = contextFactory.CreateDbContext())
        {
            await db.Database.EnsureCreatedAsync();
            db.Companies.Add(new Company { Id = companyId, Name = "Empresa de teste", RequireDeliveryProof = false });
            db.Users.Add(new ApplicationUser { Id = UserId, UserName = "owner@test.local", CompanyId = companyId, IsCompanyOwner = true });
            await db.SaveChangesAsync();
        }

        service = new ErpService(contextFactory, new TestAuthenticationStateProvider(UserId), new DiscardDocumentStorage());
    }

    [TestCleanup]
    public async Task CleanupAsync()
    {
        if (connection is not null)
            await connection.DisposeAsync();
    }

    [TestMethod]
    public async Task OnlyCompanyOwnerCanManageUsers()
    {
        Assert.IsTrue(await service.CanManageUsersAsync());

        await using (var db = contextFactory.CreateDbContext())
        {
            db.Users.Add(new ApplicationUser { Id = "staff-user", UserName = "staff@test.local", CompanyId = companyId });
            await db.SaveChangesAsync();
        }

        Assert.HasCount(2, await service.GetUsersAsync());
        var staffService = new ErpService(contextFactory, new TestAuthenticationStateProvider("staff-user"), new DiscardDocumentStorage());
        Assert.IsFalse(await staffService.CanManageUsersAsync());
        await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => staffService.GetUsersAsync());
    }

    [TestMethod]
    public async Task FreightRoutesAreValidatedCompanyScopedAndOwnerDeleted()
    {
        var customer = new Customer { Name = "Cliente de rota" };
        await service.AddCustomerAsync(customer);
        var route = new FreightRoute
        {
            CustomerId = customer.Id,
            CargoType = "Carga Geral",
            LoadLocation = "Luanda",
            UnloadLocation = "Benguela",
            Itinerary = "Luanda → Benguela",
            FreightPrice = 0,
            InternalDriverBonus = 25000
        };

        route.DistanceOutKm = -1;
        await Assert.ThrowsExactlyAsync<ErpValidationException>(() => service.AddFreightRouteAsync(route));
        route.DistanceOutKm = 500;
        await service.AddFreightRouteAsync(route);

        var savedRoute = (await service.GetWorkspaceAsync()).Routes.Single();
        Assert.AreEqual(0m, savedRoute.FreightPrice);
        Assert.AreEqual(500m, savedRoute.DistanceOutKm);
        var freight = new Freight
        {
            Reference = "FR-ROUTE-01",
            CustomerId = customer.Id,
            FreightRouteId = savedRoute.Id,
            Origin = "",
            Destination = "",
            CargoDescription = "",
            Revenue = -1
        };
        await service.AddFreightAsync(freight);
        var savedFreight = (await service.GetWorkspaceAsync()).Freights.Single();
        Assert.AreEqual("Luanda", savedFreight.Origin);
        Assert.AreEqual("Benguela", savedFreight.Destination);
        Assert.AreEqual("Carga Geral", savedFreight.CargoDescription);
        Assert.AreEqual(0m, savedFreight.Revenue);
        Assert.AreEqual(25000m, savedFreight.DriverBonus);
        await Assert.ThrowsExactlyAsync<ErpValidationException>(() => service.DeleteFreightRouteAsync(savedRoute.Id));

        var unusedRoute = new FreightRoute
        {
            CustomerId = customer.Id,
            CargoType = "Carga Geral",
            LoadLocation = "Benguela",
            UnloadLocation = "Luanda",
            Itinerary = "Benguela → Luanda",
            FreightPrice = 120000
        };
        await service.AddFreightRouteAsync(unusedRoute);
        var savedUnusedRoute = (await service.GetWorkspaceAsync()).Routes.Single(x => x.Itinerary == unusedRoute.Itinerary);

        await using (var db = contextFactory.CreateDbContext())
        {
            db.Users.Add(new ApplicationUser { Id = "staff-user", UserName = "staff@test.local", CompanyId = companyId });
            await db.SaveChangesAsync();
        }

        var staffService = new ErpService(contextFactory, new TestAuthenticationStateProvider("staff-user"), new DiscardDocumentStorage());
        await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => staffService.DeleteFreightRouteAsync(savedUnusedRoute.Id));
        await service.DeleteFreightRouteAsync(savedUnusedRoute.Id);
        Assert.AreEqual(savedRoute.Id, (await service.GetWorkspaceAsync()).Routes.Single().Id);
    }

    [TestMethod]
    public async Task SqliteRouteSchemaUpgradeIsIdempotent()
    {
        await using (var db = contextFactory.CreateDbContext())
        {
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "UserModulePermissions";""");
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "WorkOrderLines";""");
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "BackToBackContracts";""");
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "SupplierPayments";""");
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "ExpenseInvoices";""");
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "PayrollDeductionApplications";""");
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "EmployeeAllowances";""");
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "VacationRecords";""");
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "EmployeeDeductions";""");
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "PayrollEntries";""");
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "FreightRoutes";""");
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "DriverSettlementFreights";""");
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "DriverSettlementDeductions";""");
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "DriverExpenses";""");
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "DriverSettlements";""");
            await db.Database.ExecuteSqlRawAsync("""DROP TABLE "AttendanceRecords";""");
            await SqliteSchemaUpgrades.ApplyAsync(db);
            await SqliteSchemaUpgrades.ApplyAsync(db);
        }

        var workspace = await service.GetWorkspaceAsync();
        Assert.IsEmpty(workspace.Routes);
        Assert.IsEmpty(workspace.DriverSettlements);
        Assert.IsEmpty(workspace.DriverExpenses);
        Assert.IsEmpty(workspace.AttendanceRecords);
        Assert.IsEmpty(workspace.PayrollEntries);
        Assert.IsEmpty(workspace.EmployeeAllowances);
        Assert.IsEmpty(workspace.VacationRecords);
        Assert.IsEmpty(workspace.EmployeeDeductions);
        Assert.IsEmpty(workspace.ExpenseInvoices);
        Assert.IsEmpty(workspace.SupplierPayments);
        Assert.IsEmpty(workspace.BackToBackContracts);
        Assert.IsEmpty(workspace.WorkOrderLines);
        Assert.IsEmpty(workspace.UserModulePermissions);
    }

    [TestMethod]
    public async Task ExpiryAlertsIncludeOverdueAndUpcomingButExcludeBeyond90Days()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        await using (var db = contextFactory.CreateDbContext())
        {
            db.Drivers.AddRange(
                new Driver { CompanyId = companyId, Name = "Carta vencida", LicenceExpiresOn = today.AddDays(-1) },
                new Driver { CompanyId = companyId, Name = "Carta a vencer", LicenceExpiresOn = today.AddDays(30) },
                new Driver { CompanyId = companyId, Name = "Carta distante", LicenceExpiresOn = today.AddDays(91) });
            db.ErpDocuments.AddRange(
                new ErpDocument { CompanyId = companyId, Name = "Seguro da viatura", DocumentType = "Seguro", EntityType = "Viatura", EntityId = Guid.NewGuid(), ExpiresOn = today.AddDays(90) },
                new ErpDocument { CompanyId = companyId, Name = "Documento distante", DocumentType = "Licença", EntityType = "Viatura", EntityId = Guid.NewGuid(), ExpiresOn = today.AddDays(91) });
            await db.SaveChangesAsync();
        }

        var alerts = await service.GetExpiryAlertsAsync();
        Assert.HasCount(3, alerts);
        Assert.AreEqual(-1, alerts[0].DaysUntilExpiry);
        Assert.AreEqual(30, alerts[1].DaysUntilExpiry);
        Assert.AreEqual(90, alerts[2].DaysUntilExpiry);
    }

    [TestMethod]
    public async Task DriverFreightSummaryUsesClosedFreightAndStoredRouteBonus()
    {
        var customer = new Customer { Name = "Cliente de frete" };
        var driver = new Driver { Name = "Motorista de teste", IsExternal = true };
        var vehicle = new Vehicle { Registration = "LD-TESTE-01", Type = "Tractor" };
        await service.AddCustomerAsync(customer);
        await service.AddDriverAsync(driver);
        await service.AddVehicleAsync(vehicle);
        var route = new FreightRoute
        {
            CustomerId = customer.Id,
            CargoType = "Carga Geral",
            LoadLocation = "Luanda",
            UnloadLocation = "Huambo",
            Itinerary = "Luanda → Huambo",
            FreightPrice = 180000,
            InternalDriverBonus = 25000
        };
        await service.AddFreightRouteAsync(route);
        var freight = new Freight
        {
            Reference = "FR-DRIVER-01",
            CustomerId = customer.Id,
            FreightRouteId = route.Id,
            Origin = "",
            Destination = "",
            CargoDescription = "",
            Revenue = 0
        };
        await service.AddFreightAsync(freight);
        await service.PlanFreightAsync(freight.Id, vehicle.Id, driver.Id);
        await service.AdvanceFreightAsync(freight.Id);
        await service.AdvanceFreightAsync(freight.Id);
        await service.AdvanceFreightAsync(freight.Id);

        var today = DateOnly.FromDateTime(DateTime.Today);
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        var monthEnd = new DateOnly(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month));
        var summary = (await service.GetDriverFreightSummaryAsync(monthStart, monthEnd)).Single();
        Assert.AreEqual(driver.Name, summary.DriverName);
        Assert.IsTrue(summary.IsExternal);
        Assert.AreEqual(1, summary.FreightCount);
        Assert.AreEqual(180000m, summary.FreightRevenue);
        Assert.AreEqual(25000m, summary.DriverBonus);
        await Assert.ThrowsExactlyAsync<ErpValidationException>(() => service.GetDriverFreightSummaryAsync(monthEnd, monthStart));
    }

    [TestMethod]
    public async Task ContractorSettlementCalculatesHistoricalRatesAndPreventsDoubleSettlement()
    {
        var customer = new Customer { Name = "Cliente TRP" };
        var driver = new Driver
        {
            Name = "Prestador TRP",
            IsExternal = true,
            PersonalId = "BI-123",
            BankName = "Banco de teste",
            Iban = "AO06TESTE"
        };
        var vehicle = new Vehicle { Registration = "LD-TRP-01", Type = "Tractor" };
        await service.AddCustomerAsync(customer);
        await service.AddDriverAsync(driver);
        await service.AddVehicleAsync(vehicle);
        var freight = new Freight
        {
            Reference = "FR-TRP-SET-01",
            CustomerId = customer.Id,
            Origin = "Luanda",
            Destination = "Benguela",
            CargoDescription = "Contentor",
            Revenue = 100000m
        };
        await service.AddFreightAsync(freight);
        await service.PlanFreightAsync(freight.Id, vehicle.Id, driver.Id);
        await service.AdvanceFreightAsync(freight.Id);
        await service.AdvanceFreightAsync(freight.Id);
        await service.AdvanceFreightAsync(freight.Id);

        var periodStart = DateOnly.FromDateTime(DateTime.Today);
        var periodEnd = periodStart;
        await using (var db = contextFactory.CreateDbContext())
        {
            db.FuelRecords.Add(new FuelRecord
            {
                CompanyId = companyId,
                VehicleId = vehicle.Id,
                DriverId = driver.Id,
                Date = periodStart,
                QuantityLitres = 20m,
                Amount = 1000m
            });
            await db.SaveChangesAsync();
        }
        await service.AddDriverExpenseAsync(new DriverExpense
        {
            DriverId = driver.Id,
            Date = periodStart,
            Category = "Alimentação",
            Description = "Adiantamento de alimentação",
            Amount = 500m
        });
        await service.AddDriverExpenseAsync(new DriverExpense
        {
            DriverId = driver.Id,
            Date = periodStart,
            Category = "Portagens",
            Description = "Portagem",
            Amount = 20000m
        });

        var preview = await service.GetDriverSettlementPreviewAsync(driver.Id, periodStart, periodEnd);
        Assert.AreEqual(100000m, preview.FreightTotal);
        Assert.AreEqual(1000m, preview.FuelDeduction);
        Assert.AreEqual(500m, preview.MealDeduction);
        Assert.AreEqual(9850m, preview.ProvisionalSalary);
        Assert.AreEqual(640.25m, preview.EmployerTax);

        await service.CreateDriverSettlementAsync(driver.Id, periodStart, periodEnd, 800m,
            [new DriverSettlementDeductionInput("Adiantamento", "ADI-01", 250m)]);
        var workspace = await service.GetWorkspaceAsync();
        var settlement = workspace.DriverSettlements.Single();
        Assert.AreEqual(9870m, settlement.ProvisionalSalary);
        Assert.AreEqual(641.55m, settlement.EmployerTax);
        Assert.AreEqual(9620m, settlement.NetAmount);
        Assert.AreEqual("Prestador TRP", settlement.DriverName);
        Assert.AreEqual("AO06TESTE", settlement.Iban);
        Assert.AreEqual(settlement.Id, workspace.FuelRecords.Single().DriverSettlementId);
        Assert.AreEqual(settlement.Id, workspace.DriverExpenses.Single(x => x.Category == "Alimentação").DriverSettlementId);
        Assert.IsNull(workspace.DriverExpenses.Single(x => x.Category == "Portagens").DriverSettlementId);
        Assert.HasCount(1, workspace.DriverSettlementFreights);
        Assert.HasCount(1, workspace.DriverSettlementDeductions);
        Assert.IsEmpty((await service.GetDriverSettlementPreviewAsync(driver.Id, periodStart, periodEnd)).Freights);
        await Assert.ThrowsExactlyAsync<ErpValidationException>(() =>
            service.CreateDriverSettlementAsync(driver.Id, periodStart, periodEnd, 0m, []));

        await service.SetDriverSettlementPaidAsync(settlement.Id, true);
        var paid = (await service.GetWorkspaceAsync()).DriverSettlements.Single();
        Assert.AreEqual("Pago", paid.Status);
        Assert.IsNotNull(paid.PaidAt);
    }

    [TestMethod]
    public async Task AttendanceUpsertsByEmployeeAndMonthAndRequiresAbsenceDate()
    {
        var employee = new Employee { Name = "Trabalhador de teste", Department = "Operações", JobTitle = "Técnico" };
        await service.AddEmployeeAsync(employee);
        var month = "2026-03";

        await Assert.ThrowsExactlyAsync<ErpValidationException>(() => service.SaveAttendanceRecordAsync(new AttendanceRecord
        {
            EmployeeId = employee.Id,
            Month = month,
            WorkDays = 20,
            JustifiedAbsences = 1
        }));

        var first = new AttendanceRecord
        {
            EmployeeId = employee.Id,
            Month = month,
            WorkDays = 20,
            JustifiedAbsences = 1,
            UnjustifiedAbsences = 2,
            AbsenceDate = new DateOnly(2026, 3, 10),
            OvertimeHours = 5
        };
        await service.SaveAttendanceRecordAsync(first);
        var createdAt = first.CreatedAt;
        await service.SaveAttendanceRecordAsync(new AttendanceRecord
        {
            EmployeeId = employee.Id,
            Month = month,
            WorkDays = 22,
            OvertimeHours = 3
        });

        var saved = (await service.GetWorkspaceAsync()).AttendanceRecords.Single();
        Assert.AreEqual(first.Id, saved.Id);
        Assert.AreEqual(createdAt, saved.CreatedAt);
        Assert.AreEqual(22, saved.WorkDays);
        Assert.AreEqual(0, saved.JustifiedAbsences);
        Assert.AreEqual(0, saved.UnjustifiedAbsences);
        Assert.IsNull(saved.AbsenceDate);
        Assert.AreEqual(3, saved.OvertimeHours);
        await Assert.ThrowsExactlyAsync<ErpValidationException>(() => service.SaveAttendanceRecordAsync(new AttendanceRecord
        {
            EmployeeId = employee.Id,
            Month = "2026-13",
            WorkDays = 10
        }));
    }

    [TestMethod]
    public async Task HumanResourcesFlowsUseExplicitValuesAndApplyDeductionsOnce()
    {
        var employee = new Employee { Name = "Colaborador RH", Department = "Operações", JobTitle = "Técnico" };
        await service.AddEmployeeAsync(employee);
        await service.AddEmployeeDeductionAsync(new EmployeeDeduction
        {
            EmployeeId = employee.Id,
            Description = "Adiantamento confirmado",
            OriginalAmount = 1500m,
            MonthlyAmount = 1000m,
            StartPeriod = "2026-01"
        });
        await service.CreatePayrollAsync(new PayrollEntry
        {
            EmployeeId = employee.Id,
            Period = "2026-01",
            BaseSalary = 1200m,
            OtherEarnings = 300m
        });

        var workspace = await service.GetWorkspaceAsync();
        var payroll = workspace.PayrollEntries.Single();
        var deduction = workspace.EmployeeDeductions.Single();
        Assert.AreEqual(1000m, payroll.Deductions);
        Assert.AreEqual(500m, payroll.NetSalary);
        Assert.AreEqual(500m, deduction.RemainingBalance);
        Assert.AreEqual("Activa", deduction.Status);
        Assert.AreEqual(1000m, workspace.PayrollDeductionApplications.Single().Amount);

        await service.CreatePayrollAsync(new PayrollEntry
        {
            EmployeeId = employee.Id,
            Period = "2026-02",
            BaseSalary = 1500m
        });
        workspace = await service.GetWorkspaceAsync();
        Assert.AreEqual(500m, workspace.PayrollEntries.Single(x => x.Period == "2026-02").Deductions);
        Assert.AreEqual(0m, workspace.EmployeeDeductions.Single().RemainingBalance);
        Assert.AreEqual("Concluída", workspace.EmployeeDeductions.Single().Status);
        Assert.HasCount(2, workspace.PayrollDeductionApplications);

        await service.AddEmployeeAllowanceAsync(new EmployeeAllowance
        {
            EmployeeId = employee.Id,
            Type = "Férias",
            Period = "2026-03",
            Amount = 800m
        });
        await service.AddVacationRecordAsync(new VacationRecord
        {
            EmployeeId = employee.Id,
            StartDate = new DateOnly(2026, 4, 1),
            EndDate = new DateOnly(2026, 4, 5),
            Days = 5,
            Notes = "Período confirmado"
        });
        workspace = await service.GetWorkspaceAsync();
        Assert.AreEqual(800m, workspace.EmployeeAllowances.Single().Amount);
        Assert.AreEqual(5, workspace.VacationRecords.Single().Days);

        await Assert.ThrowsExactlyAsync<ErpValidationException>(() => service.AddVacationRecordAsync(new VacationRecord
        {
            EmployeeId = employee.Id,
            StartDate = new DateOnly(2026, 5, 10),
            EndDate = new DateOnly(2026, 5, 12),
            Days = 2
        }));
        await service.AddEmployeeDeductionAsync(new EmployeeDeduction
        {
            EmployeeId = employee.Id,
            Description = "Desconto superior ao salário",
            OriginalAmount = 2000m,
            MonthlyAmount = 1000m,
            StartPeriod = "2026-03"
        });
        await Assert.ThrowsExactlyAsync<ErpValidationException>(() => service.CreatePayrollAsync(new PayrollEntry
        {
            EmployeeId = employee.Id,
            Period = "2026-03",
            BaseSalary = 100m
        }));
    }

    [TestMethod]
    public async Task OpeningStockIsTraceableAndCannotBeOverdrawn()
    {
        var item = new WarehouseItem { Sku = "PART-01", Name = "Filtro", Unit = "un.", QuantityOnHand = 5, MinimumQuantity = 1 };
        await service.AddWarehouseItemAsync(item);

        await Assert.ThrowsExactlyAsync<ErpValidationException>(() => service.MoveStockAsync(item.Id, 6, false, "Consumo"));

        await using var db = contextFactory.CreateDbContext();
        var storedItem = await db.WarehouseItems.SingleAsync(x => x.Id == item.Id);
        var movements = await db.StockMovements.Where(x => x.ItemId == item.Id).ToListAsync();
        Assert.AreEqual(5m, storedItem.QuantityOnHand);
        Assert.HasCount(1, movements);
        Assert.AreEqual("Entrada", movements[0].Direction);
        Assert.AreEqual(5m, movements[0].Quantity);
    }

    [TestMethod]
    public async Task DashboardLoadsWithSqliteDateFilters()
    {
        var dashboard = await service.GetDashboardAsync();

        Assert.AreEqual("Empresa de teste", dashboard.CompanyName);
        Assert.AreEqual(0m, dashboard.MonthRevenue);
    }

    [TestMethod]
    public async Task VehicleUnderMaintenanceCannotBeAssignedToFreight()
    {
        var customer = new Customer { Name = "Cliente" };
        var vehicle = new Vehicle { Registration = "LD-01-TEST", Type = "Camião" };
        var driver = new Driver { Name = "Motorista", IsAvailable = true };
        var freight = new Freight
        {
            Reference = "FR-TEST-01",
            CustomerId = customer.Id,
            Origin = "Luanda",
            Destination = "Benguela",
            CargoDescription = "Carga",
            Revenue = 25000
        };
        await service.AddCustomerAsync(customer);
        await service.AddVehicleAsync(vehicle);
        await service.AddDriverAsync(driver);
        await service.AddFreightAsync(freight);
        await service.OpenWorkOrderAsync(new WorkOrder { VehicleId = vehicle.Id, Description = "Inspecção" });

        await Assert.ThrowsExactlyAsync<ErpValidationException>(() => service.PlanFreightAsync(freight.Id, vehicle.Id, driver.Id));

        await using var db = contextFactory.CreateDbContext();
        Assert.AreEqual("Solicitado", (await db.Freights.SingleAsync(x => x.Id == freight.Id)).Status);
        Assert.IsTrue((await db.Vehicles.SingleAsync(x => x.Id == vehicle.Id)).InMaintenance);
    }

    [TestMethod]
    public async Task InvoiceAndReceiptCreateBalancedJournalEntries()
    {
        var customer = new Customer { Name = "Cliente" };
        var vehicle = new Vehicle { Registration = "LD-02-TEST", Type = "Camião" };
        var driver = new Driver { Name = "Motorista" };
        await service.AddCustomerAsync(customer);
        await service.AddVehicleAsync(vehicle);
        await service.AddDriverAsync(driver);
        var freight = new Freight
        {
            Reference = "FR-TEST-02",
            CustomerId = customer.Id,
            Origin = "Luanda",
            Destination = "Huambo",
            CargoDescription = "Carga",
            Revenue = 125000
        };
        await service.AddFreightAsync(freight);
        await service.PlanFreightAsync(freight.Id, vehicle.Id, driver.Id);
        await service.AdvanceFreightAsync(freight.Id);
        await service.AdvanceFreightAsync(freight.Id);
        await service.AdvanceFreightAsync(freight.Id);
        await service.UpdateAccountingSettingsAsync("AR", "Revenue", "Cash", "AP", "Expense", false, false);
        var invoice = await service.CreateInvoiceAsync([freight.Id], DateOnly.FromDateTime(DateTime.Today.AddDays(30)));

        await service.ConfirmInvoiceAsync(invoice.Id);
        await service.RecordPaymentAsync(invoice.Id, invoice.Amount, DateOnly.FromDateTime(DateTime.Today), "RC-001");

        await using var db = contextFactory.CreateDbContext();
        var entries = await db.JournalEntries.Where(x => x.OriginId == invoice.Id || x.OriginType == "Recebimento").ToListAsync();
        var storedInvoice = await db.Invoices.SingleAsync(x => x.Id == invoice.Id);
        Assert.HasCount(2, entries);
        Assert.IsTrue(entries.All(x => x.Amount > 0 && !string.IsNullOrWhiteSpace(x.DebitAccount) && !string.IsNullOrWhiteSpace(x.CreditAccount)));
        Assert.IsTrue(entries.All(x => x.Amount == invoice.Amount));
        Assert.AreEqual("Liquidada", storedInvoice.Status);
    }

    [TestMethod]
    public async Task SupplierPaymentsAndBackToBackRequireReceivedCustomerInvoice()
    {
        var supplier = new Supplier { Name = "Fornecedor local" };
        var customer = new Customer { Name = "Cliente local" };
        var vehicle = new Vehicle { Registration = "LD-BTB-01", Type = "Camião" };
        var driver = new Driver { Name = "Motorista local" };
        await service.AddSupplierAsync(supplier);
        await service.AddCustomerAsync(customer);
        await service.AddVehicleAsync(vehicle);
        await service.AddDriverAsync(driver);
        var expense = new ExpenseInvoice
        {
            SupplierId = supplier.Id,
            Reference = "FD-BTB-01",
            Description = "Serviço subcontratado",
            IssueDate = DateOnly.FromDateTime(DateTime.Today),
            DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(30)),
            Amount = 80000m
        };
        await service.CreateExpenseInvoiceAsync(expense);
        var freight = new Freight
        {
            Reference = "FR-BTB-01",
            CustomerId = customer.Id,
            Origin = "Luanda",
            Destination = "Benguela",
            CargoDescription = "Carga",
            Revenue = 100000m
        };
        await service.AddFreightAsync(freight);
        await service.PlanFreightAsync(freight.Id, vehicle.Id, driver.Id);
        await service.AdvanceFreightAsync(freight.Id);
        await service.AdvanceFreightAsync(freight.Id);
        await service.AdvanceFreightAsync(freight.Id);
        await service.UpdateAccountingSettingsAsync("AR", "Revenue", "Cash", "AP", "Expense", false, false);
        var invoice = await service.CreateInvoiceAsync([freight.Id], DateOnly.FromDateTime(DateTime.Today.AddDays(30)));

        var contract = new BackToBackContract
        {
            CustomerInvoiceId = invoice.Id,
            ExpenseInvoiceId = expense.Id,
            SupplierId = supplier.Id,
            Reference = "BTB-01",
            Amount = 80000m
        };
        await Assert.ThrowsExactlyAsync<ErpValidationException>(() => service.CreateBackToBackContractAsync(contract));

        await service.ConfirmInvoiceAsync(invoice.Id);
        await service.RecordPaymentAsync(invoice.Id, invoice.Amount, DateOnly.FromDateTime(DateTime.Today), "RC-BTB");
        await service.CreateBackToBackContractAsync(contract);
        await service.PayExpenseInvoiceAsync(expense.Id, 30000m, DateOnly.FromDateTime(DateTime.Today), "PG-BTB-01");

        var workspace = await service.GetWorkspaceAsync();
        Assert.AreEqual("Liberado", workspace.BackToBackContracts.Single().Status);
        Assert.AreEqual("Pendente", workspace.ExpenseInvoices.Single().Status);
        Assert.AreEqual(30000m, workspace.ExpenseInvoices.Single().AmountPaid);
        await service.SetBackToBackPaidAsync(contract.Id, true);
        Assert.AreEqual("Pago", (await service.GetWorkspaceAsync()).BackToBackContracts.Single().Status);
    }

    [TestMethod]
    public async Task ModulePermissionsRestrictStaffAndOwnerKeepsFullAccess()
    {
        await using (var db = contextFactory.CreateDbContext())
        {
            db.Users.Add(new ApplicationUser { Id = "staff-permissions", UserName = "staff-permissions@test.local", CompanyId = companyId });
            await db.SaveChangesAsync();
        }
        var staffService = new ErpService(contextFactory, new TestAuthenticationStateProvider("staff-permissions"), new DiscardDocumentStorage());
        Assert.IsFalse(await staffService.CanAccessModuleAsync("pagamentos-fornecedores"));
        await service.SetUserModulePermissionAsync("staff-permissions", "pagamentos-fornecedores", true, false);
        Assert.IsTrue(await staffService.CanAccessModuleAsync("pagamentos-fornecedores"));
        await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => staffService.CreateExpenseInvoiceAsync(new ExpenseInvoice
        {
            SupplierId = Guid.NewGuid(),
            Reference = "FD-DENIED",
            Description = "Negado",
            IssueDate = DateOnly.FromDateTime(DateTime.Today),
            DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            Amount = 1m
        }));
        Assert.IsTrue(await service.CanAccessModuleAsync("pagamentos-fornecedores"));
    }

    [TestMethod]
    public async Task AccountingReportProducesJournalAndBalanceForSelectedPeriod()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        await service.AddJournalEntryAsync(new JournalEntry
        {
            Description = "Lançamento local",
            DebitAccount = "AR",
            CreditAccount = "Revenue",
            Amount = 1250m,
            OriginType = "Manual",
            UserId = "",
            EntryDate = today
        });
        var report = await service.GetAccountingReportAsync(today, today);
        Assert.HasCount(1, report.Journal);
        Assert.HasCount(2, report.Balances);
        Assert.AreEqual(1250m, report.Balances.Single(x => x.Account == "AR").Balance);
        Assert.AreEqual(-1250m, report.Balances.Single(x => x.Account == "Revenue").Balance);
    }

    [TestMethod]
    public async Task CompanyDataCannotBeReadOrChangedAcrossTenantBoundary()
    {
        var otherCompanyId = Guid.NewGuid();
        var foreignItem = new WarehouseItem { CompanyId = otherCompanyId, Sku = "FOREIGN", Name = "Outro", Unit = "un.", QuantityOnHand = 9 };
        await using (var db = contextFactory.CreateDbContext())
        {
            db.Companies.Add(new Company { Id = otherCompanyId, Name = "Outra empresa" });
            db.WarehouseItems.Add(foreignItem);
            await db.SaveChangesAsync();
        }

        await Assert.ThrowsExactlyAsync<ErpValidationException>(() => service.MoveStockAsync(foreignItem.Id, 1, false, "Tentativa"));

        await using var verify = contextFactory.CreateDbContext();
        Assert.AreEqual(9m, (await verify.WarehouseItems.SingleAsync(x => x.Id == foreignItem.Id)).QuantityOnHand);
    }

    [TestMethod]
    public async Task DocumentDownloadsAreScopedToTheAuthenticatedCompany()
    {
        var foreignCompanyId = Guid.NewGuid();
        var companyDocument = new ErpDocument
        {
            CompanyId = companyId,
            Name = "Documento da empresa",
            DocumentType = "Contrato",
            EntityType = "Frete",
            EntityId = Guid.NewGuid(),
            UploadedFileName = "empresa.pdf",
            StorageKey = $"{companyId:N}/company.pdf"
        };
        var foreignDocument = new ErpDocument
        {
            CompanyId = foreignCompanyId,
            Name = "Documento confidencial",
            DocumentType = "Contrato",
            EntityType = "Frete",
            EntityId = Guid.NewGuid(),
            UploadedFileName = "contrato.pdf",
            StorageKey = $"{foreignCompanyId:N}/foreign.pdf"
        };
        await using (var db = contextFactory.CreateDbContext())
        {
            db.Companies.Add(new Company { Id = foreignCompanyId, Name = "Outra empresa" });
            db.ErpDocuments.Add(companyDocument);
            db.ErpDocuments.Add(foreignDocument);
            await db.SaveChangesAsync();
        }

        var companyDownload = await service.GetDocumentDownloadAsync(companyDocument.Id, UserId);
        var download = await service.GetDocumentDownloadAsync(foreignDocument.Id, UserId);

        Assert.IsNotNull(companyDownload);
        Assert.AreEqual("empresa.pdf", companyDownload.FileName);
        await companyDownload.Content.DisposeAsync();
        Assert.IsNull(download);
    }

    private sealed class TestDbContextFactory(DbContextOptions<ApplicationDbContext> options) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => new(options);
        public Task<ApplicationDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(CreateDbContext());
    }

    private sealed class TestAuthenticationStateProvider(string userId) : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var identity = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId)], "test");
            return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity)));
        }
    }

    private sealed class DiscardDocumentStorage : IErpDocumentStorage
    {
        public Task<string> SaveAsync(Guid companyId, Guid documentId, string extension, Stream content, CancellationToken cancellationToken) =>
            Task.FromResult($"{companyId:N}/{documentId:N}{extension}");

        public Task DeleteAsync(string storageKey, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task<Stream> OpenReadAsync(string storageKey, CancellationToken cancellationToken) =>
            Task.FromResult<Stream>(new MemoryStream());
    }
}
