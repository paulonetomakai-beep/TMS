using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SaresErp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<PayrollEntry> PayrollEntries => Set<PayrollEntry>();
    public DbSet<PayrollDeductionApplication> PayrollDeductionApplications => Set<PayrollDeductionApplication>();
    public DbSet<EmployeeAllowance> EmployeeAllowances => Set<EmployeeAllowance>();
    public DbSet<VacationRecord> VacationRecords => Set<VacationRecord>();
    public DbSet<EmployeeDeduction> EmployeeDeductions => Set<EmployeeDeduction>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Freight> Freights => Set<Freight>();
    public DbSet<FreightRoute> FreightRoutes => Set<FreightRoute>();
    public DbSet<WarehouseItem> WarehouseItems => Set<WarehouseItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
    public DbSet<WorkOrderLine> WorkOrderLines => Set<WorkOrderLine>();
    public DbSet<FuelRecord> FuelRecords => Set<FuelRecord>();
    public DbSet<DriverExpense> DriverExpenses => Set<DriverExpense>();
    public DbSet<DriverSettlement> DriverSettlements => Set<DriverSettlement>();
    public DbSet<DriverSettlementDeduction> DriverSettlementDeductions => Set<DriverSettlementDeduction>();
    public DbSet<DriverSettlementFreight> DriverSettlementFreights => Set<DriverSettlementFreight>();
    public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();
    public DbSet<ExpenseInvoice> ExpenseInvoices => Set<ExpenseInvoice>();
    public DbSet<SupplierPayment> SupplierPayments => Set<SupplierPayment>();
    public DbSet<BackToBackContract> BackToBackContracts => Set<BackToBackContract>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceLine> InvoiceLines => Set<InvoiceLine>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
    public DbSet<ErpDocument> ErpDocuments => Set<ErpDocument>();
    public DbSet<AuditRecord> AuditRecords => Set<AuditRecord>();
    public DbSet<UserModulePermission> UserModulePermissions => Set<UserModulePermission>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        if (Database.IsSqlite())
        {
            var utcTicksConverter = new ValueConverter<DateTimeOffset, long>(
                value => value.UtcTicks,
                value => new DateTimeOffset(value, TimeSpan.Zero));
            foreach (var property in builder.Model.GetEntityTypes().SelectMany(entity => entity.GetProperties())
                         .Where(property => property.ClrType == typeof(DateTimeOffset) || property.ClrType == typeof(DateTimeOffset?)))
                property.SetValueConverter(utcTicksConverter);
        }

        builder.Entity<Company>().Property(company => company.Name).HasMaxLength(200);
        builder.Entity<CompanyRecord>().UseTpcMappingStrategy();
        builder.Entity<CompanyRecord>().Property(record => record.Id).ValueGeneratedNever();
        builder.Entity<ApplicationUser>().HasOne<Company>().WithMany()
            .HasForeignKey(user => user.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Customer>().HasIndex(record => new { record.CompanyId, record.Name });
        builder.Entity<Vehicle>().HasIndex(record => new { record.CompanyId, record.Registration }).IsUnique();
        builder.Entity<WarehouseItem>().HasIndex(record => new { record.CompanyId, record.Sku }).IsUnique();
        builder.Entity<Freight>().HasIndex(record => new { record.CompanyId, record.Reference }).IsUnique();
        builder.Entity<Freight>().HasOne<Customer>().WithMany().HasForeignKey(freight => freight.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Freight>().HasOne<FreightRoute>().WithMany().HasForeignKey(freight => freight.FreightRouteId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<FreightRoute>().HasOne<Customer>().WithMany().HasForeignKey(route => route.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<FreightRoute>().HasIndex(route => new { route.CompanyId, route.CustomerId, route.IsActive });
        builder.Entity<FreightRoute>().Property(route => route.TripType).HasMaxLength(30);
        builder.Entity<FreightRoute>().Property(route => route.CargoType).HasMaxLength(80);
        builder.Entity<FreightRoute>().Property(route => route.LoadLocation).HasMaxLength(300);
        builder.Entity<FreightRoute>().Property(route => route.UnloadLocation).HasMaxLength(300);
        builder.Entity<FreightRoute>().Property(route => route.ReturnLocation).HasMaxLength(300);
        builder.Entity<FreightRoute>().Property(route => route.Itinerary).HasMaxLength(500);
        builder.Entity<FreightRoute>().Property(route => route.Notes).HasMaxLength(2000);
        builder.Entity<Freight>().HasOne<Vehicle>().WithMany().HasForeignKey(freight => freight.VehicleId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Freight>().HasOne<Driver>().WithMany().HasForeignKey(freight => freight.DriverId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Driver>().HasOne<Employee>().WithMany().HasForeignKey(driver => driver.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<AttendanceRecord>().HasOne<Employee>().WithMany().HasForeignKey(record => record.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<AttendanceRecord>().HasIndex(record => new { record.CompanyId, record.EmployeeId, record.Month }).IsUnique();
        builder.Entity<PayrollEntry>().HasOne<Employee>().WithMany().HasForeignKey(record => record.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<PayrollEntry>().HasIndex(record => new { record.CompanyId, record.EmployeeId, record.Period }).IsUnique();
        builder.Entity<PayrollDeductionApplication>().HasOne<PayrollEntry>().WithMany().HasForeignKey(record => record.PayrollEntryId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<PayrollDeductionApplication>().HasOne<EmployeeDeduction>().WithMany().HasForeignKey(record => record.DeductionId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<PayrollDeductionApplication>().HasIndex(record => new { record.CompanyId, record.PayrollEntryId, record.DeductionId }).IsUnique();
        builder.Entity<EmployeeAllowance>().HasOne<Employee>().WithMany().HasForeignKey(record => record.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<EmployeeAllowance>().HasIndex(record => new { record.CompanyId, record.EmployeeId, record.Type, record.Period }).IsUnique();
        builder.Entity<VacationRecord>().HasOne<Employee>().WithMany().HasForeignKey(record => record.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<VacationRecord>().HasIndex(record => new { record.CompanyId, record.EmployeeId, record.StartDate });
        builder.Entity<EmployeeDeduction>().HasOne<Employee>().WithMany().HasForeignKey(record => record.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<EmployeeDeduction>().HasIndex(record => new { record.CompanyId, record.EmployeeId, record.Status });
        builder.Entity<StockMovement>().HasOne<WarehouseItem>().WithMany().HasForeignKey(movement => movement.ItemId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<StockMovement>().HasOne<WorkOrder>().WithMany().HasForeignKey(movement => movement.WorkOrderId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<WorkOrder>().HasOne<Vehicle>().WithMany().HasForeignKey(order => order.VehicleId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<WorkOrder>().HasOne<Supplier>().WithMany().HasForeignKey(order => order.SupplierId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<WorkOrderLine>().HasOne<WorkOrder>().WithMany().HasForeignKey(line => line.WorkOrderId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<WorkOrderLine>().HasOne<WarehouseItem>().WithMany().HasForeignKey(line => line.ItemId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<WorkOrderLine>().HasOne<Supplier>().WithMany().HasForeignKey(line => line.SupplierId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<WorkOrderLine>().HasIndex(line => new { line.CompanyId, line.WorkOrderId });
        builder.Entity<FuelRecord>().HasOne<Vehicle>().WithMany().HasForeignKey(record => record.VehicleId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<FuelRecord>().HasOne<Driver>().WithMany().HasForeignKey(record => record.DriverId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<DriverExpense>().HasOne<Driver>().WithMany().HasForeignKey(record => record.DriverId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<DriverExpense>().HasOne<Vehicle>().WithMany().HasForeignKey(record => record.VehicleId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<DriverSettlement>().HasOne<Driver>().WithMany().HasForeignKey(record => record.DriverId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<FuelRecord>().HasOne<DriverSettlement>().WithMany().HasForeignKey(record => record.DriverSettlementId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<DriverExpense>().HasOne<DriverSettlement>().WithMany().HasForeignKey(record => record.DriverSettlementId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<DriverSettlementDeduction>().HasOne<DriverSettlement>().WithMany().HasForeignKey(record => record.SettlementId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<DriverSettlementFreight>().HasOne<DriverSettlement>().WithMany().HasForeignKey(record => record.SettlementId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<DriverSettlementFreight>().HasOne<Freight>().WithMany().HasForeignKey(record => record.FreightId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<DriverSettlementFreight>().HasIndex(record => new { record.CompanyId, record.FreightId }).IsUnique();
        builder.Entity<DriverSettlementFreight>().HasIndex(record => new { record.CompanyId, record.SettlementId });
        builder.Entity<DriverSettlement>().HasIndex(record => new { record.CompanyId, record.Reference }).IsUnique();
        builder.Entity<DriverSettlement>().HasIndex(record => new { record.CompanyId, record.DriverId, record.PeriodStart });
        builder.Entity<DriverExpense>().HasIndex(record => new { record.CompanyId, record.DriverId, record.Date });
        builder.Entity<PurchaseRequest>().HasOne<Supplier>().WithMany().HasForeignKey(request => request.SupplierId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<PurchaseRequest>().HasOne<WarehouseItem>().WithMany().HasForeignKey(request => request.ItemId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ExpenseInvoice>().HasOne<Supplier>().WithMany().HasForeignKey(invoice => invoice.SupplierId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ExpenseInvoice>().HasIndex(invoice => new { invoice.CompanyId, invoice.Reference }).IsUnique();
        builder.Entity<SupplierPayment>().HasOne<ExpenseInvoice>().WithMany().HasForeignKey(payment => payment.ExpenseInvoiceId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<SupplierPayment>().HasIndex(payment => new { payment.CompanyId, payment.ExpenseInvoiceId });
        builder.Entity<BackToBackContract>().HasOne<Invoice>().WithMany().HasForeignKey(contract => contract.CustomerInvoiceId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<BackToBackContract>().HasOne<ExpenseInvoice>().WithMany().HasForeignKey(contract => contract.ExpenseInvoiceId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<BackToBackContract>().HasOne<Supplier>().WithMany().HasForeignKey(contract => contract.SupplierId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<BackToBackContract>().HasIndex(contract => new { contract.CompanyId, contract.Reference }).IsUnique();
        builder.Entity<Invoice>().HasOne<Customer>().WithMany().HasForeignKey(invoice => invoice.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Invoice>().HasMany(invoice => invoice.Lines).WithOne()
            .HasForeignKey(line => line.InvoiceId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<InvoiceLine>().HasOne<Freight>().WithMany().HasForeignKey(line => line.FreightId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<InvoiceLine>().HasIndex(line => new { line.InvoiceId, line.FreightId }).IsUnique();
        builder.Entity<Payment>().HasOne<Invoice>().WithMany().HasForeignKey(payment => payment.InvoiceId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<StockMovement>().HasIndex(record => new { record.CompanyId, record.ItemId, record.CreatedAt });
        builder.Entity<JournalEntry>().HasIndex(record => new { record.CompanyId, record.OriginType, record.OriginId });
        builder.Entity<JournalEntry>().HasIndex(record => new { record.CompanyId, record.EntryDate });
        builder.Entity<UserModulePermission>().HasOne<ApplicationUser>().WithMany().HasForeignKey(permission => permission.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<UserModulePermission>().HasIndex(permission => new { permission.CompanyId, permission.UserId, permission.ModuleKey }).IsUnique();
    }
}
