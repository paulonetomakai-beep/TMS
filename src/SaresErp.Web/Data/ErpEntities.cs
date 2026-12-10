namespace SaresErp.Data;

public abstract class CompanyRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class Company
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public string? TaxNumber { get; set; }
    public string Currency { get; set; } = "AOA";
    public bool RequireDeliveryProof { get; set; } = true;
    public bool BlockExpiredDriverLicence { get; set; }
    public string? ReceivablesAccount { get; set; }
    public string? RevenueAccount { get; set; }
    public string? CashAccount { get; set; }
    public string? PayablesAccount { get; set; }
    public string? ExpenseAccount { get; set; }
}

public sealed class Customer : CompanyRecord
{
    public required string Name { get; set; }
    public string? TaxNumber { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
}

public sealed class Supplier : CompanyRecord
{
    public required string Name { get; set; }
    public string? TaxNumber { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? ContactPerson { get; set; }
    public string? BankName { get; set; }
    public string? Iban { get; set; }
    public int PaymentTermDays { get; set; }
}

public sealed class Employee : CompanyRecord
{
    public required string Name { get; set; }
    public string? Department { get; set; }
    public string? JobTitle { get; set; }
}

public sealed class AttendanceRecord : CompanyRecord
{
    public Guid EmployeeId { get; set; }
    public required string Month { get; set; }
    public int WorkDays { get; set; }
    public int JustifiedAbsences { get; set; }
    public int UnjustifiedAbsences { get; set; }
    public DateOnly? AbsenceDate { get; set; }
    public int OvertimeHours { get; set; }
}

public sealed class PayrollEntry : CompanyRecord
{
    public Guid EmployeeId { get; set; }
    public required string Period { get; set; }
    public decimal BaseSalary { get; set; }
    public decimal OtherEarnings { get; set; }
    public decimal Deductions { get; set; }
    public decimal NetSalary { get; set; }
    public string Status { get; set; } = "Processada";
    public DateTimeOffset? PaidAt { get; set; }
}

public sealed class PayrollDeductionApplication : CompanyRecord
{
    public Guid PayrollEntryId { get; set; }
    public Guid DeductionId { get; set; }
    public decimal Amount { get; set; }
}

public sealed class EmployeeAllowance : CompanyRecord
{
    public Guid EmployeeId { get; set; }
    public required string Type { get; set; }
    public required string Period { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Pendente";
    public DateTimeOffset? PaidAt { get; set; }
}

public sealed class VacationRecord : CompanyRecord
{
    public Guid EmployeeId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int Days { get; set; }
    public string Status { get; set; } = "Planeada";
    public string? Notes { get; set; }
}

public sealed class EmployeeDeduction : CompanyRecord
{
    public Guid EmployeeId { get; set; }
    public required string Description { get; set; }
    public decimal OriginalAmount { get; set; }
    public decimal RemainingBalance { get; set; }
    public decimal MonthlyAmount { get; set; }
    public required string StartPeriod { get; set; }
    public string Status { get; set; } = "Activa";
}

public sealed class Driver : CompanyRecord
{
    public required string Name { get; set; }
    public bool IsExternal { get; set; }
    public Guid? EmployeeId { get; set; }
    public DateOnly? LicenceExpiresOn { get; set; }
    public string? LicenceCategory { get; set; }
    public string? PersonalId { get; set; }
    public string? BankName { get; set; }
    public string? Iban { get; set; }
    public string? Phone { get; set; }
    public bool IsAvailable { get; set; } = true;
}

public sealed class Vehicle : CompanyRecord
{
    public required string Registration { get; set; }
    public required string Type { get; set; }
    public string? Model { get; set; }
    public string Ownership { get; set; } = "Própria";
    public decimal OdometerKm { get; set; }
    public bool IsOperational { get; set; } = true;
    public bool InMaintenance { get; set; }
    public string? Vin { get; set; }
    public int? Year { get; set; }
    public string? ChassisNumber { get; set; }
    public DateOnly? AcquisitionDate { get; set; }
    public DateOnly? InsuranceExpiresOn { get; set; }
    public DateOnly? InspectionExpiresOn { get; set; }
    public string? CurrentLocation { get; set; }
    public string? Notes { get; set; }
}

public sealed class Freight : CompanyRecord
{
    public required string Reference { get; set; }
    public Guid CustomerId { get; set; }
    public Guid? FreightRouteId { get; set; }
    public required string Origin { get; set; }
    public required string Destination { get; set; }
    public required string CargoDescription { get; set; }
    public string Status { get; set; } = "Solicitado";
    public Guid? VehicleId { get; set; }
    public Guid? DriverId { get; set; }
    public decimal Revenue { get; set; }
    public decimal DriverBonus { get; set; }
    public bool HasDeliveryProof { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }
}

public sealed class FreightRoute : CompanyRecord
{
    public Guid CustomerId { get; set; }
    public string TripType { get; set; } = "INTERPROVINCIAL";
    public required string CargoType { get; set; }
    public required string LoadLocation { get; set; }
    public required string UnloadLocation { get; set; }
    public string? ReturnLocation { get; set; }
    public required string Itinerary { get; set; }
    public decimal DistanceOutKm { get; set; }
    public decimal DistanceReturnKm { get; set; }
    public decimal FreightPrice { get; set; }
    public decimal InternalDriverBonus { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
}

public sealed class WarehouseItem : CompanyRecord
{
    public required string Sku { get; set; }
    public required string Name { get; set; }
    public required string Unit { get; set; }
    public decimal QuantityOnHand { get; set; }
    public decimal MinimumQuantity { get; set; }
    public decimal UnitCost { get; set; }
}

public sealed class StockMovement : CompanyRecord
{
    public Guid ItemId { get; set; }
    public decimal Quantity { get; set; }
    public required string Direction { get; set; }
    public required string Reason { get; set; }
    public Guid? WorkOrderId { get; set; }
    public required string UserId { get; set; }
}

public sealed class WorkOrder : CompanyRecord
{
    public Guid VehicleId { get; set; }
    public required string Description { get; set; }
    public string Status { get; set; } = "Aberta";
    public string? ExecutionNotes { get; set; }
    public decimal Cost { get; set; }
    public bool AccountingPosted { get; set; }
    public Guid? SupplierId { get; set; }
    public decimal? OdometerKm { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? ReturnedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}

public sealed class WorkOrderLine : CompanyRecord
{
    public Guid WorkOrderId { get; set; }
    public required string Type { get; set; }
    public required string Description { get; set; }
    public decimal Quantity { get; set; } = 1m;
    public decimal UnitCost { get; set; }
    public Guid? ItemId { get; set; }
    public Guid? SupplierId { get; set; }
}

public sealed class FuelRecord : CompanyRecord
{
    public Guid VehicleId { get; set; }
    public Guid? DriverId { get; set; }
    public Guid? DriverSettlementId { get; set; }
    public decimal QuantityLitres { get; set; }
    public decimal Amount { get; set; }
    public decimal? OdometerKm { get; set; }
    public DateOnly Date { get; set; }
    public bool AccountingPosted { get; set; }
}

public sealed class DriverExpense : CompanyRecord
{
    public Guid DriverId { get; set; }
    public Guid? VehicleId { get; set; }
    public Guid? DriverSettlementId { get; set; }
    public DateOnly Date { get; set; }
    public required string Category { get; set; }
    public required string Description { get; set; }
    public decimal Amount { get; set; }
}

public sealed class DriverSettlement : CompanyRecord
{
    public Guid DriverId { get; set; }
    public required string Reference { get; set; }
    public required string DriverName { get; set; }
    public string? PersonalId { get; set; }
    public string? BankName { get; set; }
    public string? Iban { get; set; }
    public DateOnly PeriodStart { get; set; }
    public DateOnly PeriodEnd { get; set; }
    public decimal FreightTotal { get; set; }
    public decimal FuelDeduction { get; set; }
    public decimal MealDeduction { get; set; }
    public decimal NetFreightTotal { get; set; }
    public decimal ProvisionalSalary { get; set; }
    public decimal EmployerTax { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetAmount { get; set; }
    public string Status { get; set; } = "Pendente";
    public DateTimeOffset? PaidAt { get; set; }
}

public sealed class DriverSettlementDeduction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SettlementId { get; set; }
    public required string Description { get; set; }
    public string? Reference { get; set; }
    public decimal Amount { get; set; }
}

public sealed class DriverSettlementFreight : CompanyRecord
{
    public Guid SettlementId { get; set; }
    public Guid FreightId { get; set; }
}

public sealed class PurchaseRequest : CompanyRecord
{
    public Guid SupplierId { get; set; }
    public Guid? ItemId { get; set; }
    public required string Description { get; set; }
    public decimal Quantity { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Pendente";
}

public sealed class ExpenseInvoice : CompanyRecord
{
    public Guid SupplierId { get; set; }
    public required string Reference { get; set; }
    public required string Description { get; set; }
    public DateOnly IssueDate { get; set; }
    public DateOnly DueDate { get; set; }
    public decimal Amount { get; set; }
    public decimal AmountPaid { get; set; }
    public string Status { get; set; } = "Pendente";
    public bool AccountingPosted { get; set; }
    public string? ExpenseAccount { get; set; }
    public string? PayablesAccount { get; set; }
}

public sealed class SupplierPayment : CompanyRecord
{
    public Guid ExpenseInvoiceId { get; set; }
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; }
    public required string Reference { get; set; }
}

public sealed class BackToBackContract : CompanyRecord
{
    public Guid CustomerInvoiceId { get; set; }
    public Guid ExpenseInvoiceId { get; set; }
    public Guid SupplierId { get; set; }
    public required string Reference { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Pendente";
}

public sealed class Invoice : CompanyRecord
{
    public required string Reference { get; set; }
    public Guid CustomerId { get; set; }
    public decimal Amount { get; set; }
    public decimal AmountPaid { get; set; }
    public string Status { get; set; } = "Rascunho";
    public DateOnly DueOn { get; set; }
    public List<InvoiceLine> Lines { get; set; } = [];
}

public sealed class InvoiceLine
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid InvoiceId { get; set; }
    public Guid FreightId { get; set; }
    public decimal Amount { get; set; }
}

public sealed class Payment : CompanyRecord
{
    public Guid InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; }
    public required string Reference { get; set; }
}

public sealed class JournalEntry : CompanyRecord
{
    public required string Description { get; set; }
    public required string DebitAccount { get; set; }
    public required string CreditAccount { get; set; }
    public decimal Amount { get; set; }
    public required string OriginType { get; set; }
    public Guid? OriginId { get; set; }
    public required string UserId { get; set; }
    public DateOnly EntryDate { get; set; }
}

public sealed class ErpDocument : CompanyRecord
{
    public required string Name { get; set; }
    public required string DocumentType { get; set; }
    public required string EntityType { get; set; }
    public Guid EntityId { get; set; }
    public DateOnly? ExpiresOn { get; set; }
    public string UploadedFileName { get; set; } = "";
    public string? StorageKey { get; set; }
    public long SizeBytes { get; set; }
}

public sealed class AuditRecord : CompanyRecord
{
    public required string UserId { get; set; }
    public required string Action { get; set; }
    public required string EntityType { get; set; }
    public Guid EntityId { get; set; }
    public required string Summary { get; set; }
}

public sealed class UserModulePermission : CompanyRecord
{
    public required string UserId { get; set; }
    public required string ModuleKey { get; set; }
    public bool CanView { get; set; }
    public bool CanEdit { get; set; }
}
