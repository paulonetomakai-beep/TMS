using Microsoft.EntityFrameworkCore;

namespace SaresErp.Data;

public sealed record DashboardKpi(string Label, string Value, string? Detail = null);

public sealed record SpecializedDashboardSnapshot(
    string Title,
    IReadOnlyList<DashboardKpi> Kpis,
    IReadOnlyList<string> AttentionItems);

public sealed record AccountingPeriodRow(
    DateOnly Date,
    string Description,
    string DebitAccount,
    string CreditAccount,
    decimal Amount,
    string OriginType);

public sealed record AccountingBalanceRow(string Account, decimal Debit, decimal Credit)
{
    public decimal Balance => Debit - Credit;
}

public sealed record AccountingReport(
    IReadOnlyList<AccountingPeriodRow> Journal,
    IReadOnlyList<AccountingBalanceRow> Balances);

public sealed partial class ErpService
{
    public static readonly string[] ModuleKeys =
    [
        "operacoes", "clientes", "frota", "financas", "direcao", "painel-operacoes", "painel-clientes",
        "painel-frota", "painel-financas", "crm", "transportes", "rotas",
        "resumo-motoristas", "liquidacoes", "armazem", "manutencao", "combustivel", "rh",
        "presencas", "salarios", "subsídios", "ferias", "descontos", "compras", "fornecedores",
        "pagamentos-fornecedores", "subcontratados", "contabilidade", "documentos", "alertas",
        "auditoria", "utilizadores"
    ];

    public async Task<SpecializedDashboardSnapshot> GetSpecializedDashboardAsync(
        string moduleKey,
        CancellationToken cancellationToken = default)
    {
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var from = new DateOnly(DateTime.Today.Year, DateTime.Today.Month, 1);
        var to = from.AddMonths(1);
        var kpis = new List<DashboardKpi>();
        var attention = new List<string>();

        switch (moduleKey.ToLowerInvariant())
        {
            case "operacoes" or "painel-operacoes":
                kpis.Add(new("Fretes em curso", (await db.Freights.CountAsync(x => x.CompanyId == scope.CompanyId && x.Status == "Em curso", cancellationToken)).ToString()));
                kpis.Add(new("Fretes encerrados no mês", (await db.Freights.CountAsync(x => x.CompanyId == scope.CompanyId && x.Status == "Encerrado" && x.ClosedAt >= ToLocalDayStart(from) && x.ClosedAt < ToLocalDayStart(to), cancellationToken)).ToString()));
                kpis.Add(new("Receita encerrada", Money(await db.Freights.Where(x => x.CompanyId == scope.CompanyId && x.Status == "Encerrado" && x.ClosedAt >= ToLocalDayStart(from) && x.ClosedAt < ToLocalDayStart(to)).SumAsync(x => (decimal?)x.Revenue, cancellationToken) ?? 0m)));
                kpis.Add(new("Viaturas em circulação", (await db.Freights.CountAsync(x => x.CompanyId == scope.CompanyId && x.Status == "Em curso" && x.VehicleId != null, cancellationToken)).ToString()));
                break;
            case "clientes" or "painel-clientes":
                kpis.Add(new("Clientes", (await db.Customers.CountAsync(x => x.CompanyId == scope.CompanyId, cancellationToken)).ToString()));
                kpis.Add(new("Facturas confirmadas", (await db.Invoices.CountAsync(x => x.CompanyId == scope.CompanyId && x.Status == "Confirmada", cancellationToken)).ToString()));
                kpis.Add(new("A receber", Money(await db.Invoices.Where(x => x.CompanyId == scope.CompanyId && x.Status == "Confirmada").SumAsync(x => (decimal?)(x.Amount - x.AmountPaid), cancellationToken) ?? 0m)));
                kpis.Add(new("Recebido no mês", Money(await db.Payments.Where(x => x.CompanyId == scope.CompanyId && x.Date >= from && x.Date < to).SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0m)));
                break;
            case "frota" or "painel-frota":
                kpis.Add(new("Viaturas operacionais", (await db.Vehicles.CountAsync(x => x.CompanyId == scope.CompanyId && x.IsOperational && !x.InMaintenance, cancellationToken)).ToString()));
                kpis.Add(new("Em manutenção", (await db.Vehicles.CountAsync(x => x.CompanyId == scope.CompanyId && x.InMaintenance, cancellationToken)).ToString()));
                kpis.Add(new("Custos de manutenção", Money(await db.WorkOrders.Where(x => x.CompanyId == scope.CompanyId).SumAsync(x => (decimal?)x.Cost, cancellationToken) ?? 0m)));
                kpis.Add(new("Stock abaixo do mínimo", (await db.WarehouseItems.CountAsync(x => x.CompanyId == scope.CompanyId && x.QuantityOnHand < x.MinimumQuantity, cancellationToken)).ToString()));
                break;
            case "financas" or "painel-financas":
                kpis.Add(new("Receitas facturadas", Money(await db.Invoices.Where(x => x.CompanyId == scope.CompanyId && x.Status != "Rascunho").SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0m)));
                kpis.Add(new("Contas a receber", Money(await db.Invoices.Where(x => x.CompanyId == scope.CompanyId && x.Status == "Confirmada").SumAsync(x => (decimal?)(x.Amount - x.AmountPaid), cancellationToken) ?? 0m)));
                kpis.Add(new("Fornecedores em aberto", Money(await db.ExpenseInvoices.Where(x => x.CompanyId == scope.CompanyId && x.Status != "Paga").SumAsync(x => (decimal?)(x.Amount - x.AmountPaid), cancellationToken) ?? 0m)));
                kpis.Add(new("Tesouraria registada", Money(await db.Payments.Where(x => x.CompanyId == scope.CompanyId).SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0m)));
                break;
            case "direcao":
                kpis.Add(new("Fretes abertos", (await db.Freights.CountAsync(x => x.CompanyId == scope.CompanyId && x.Status != "Encerrado", cancellationToken)).ToString()));
                kpis.Add(new("Receitas", Money(await db.Invoices.Where(x => x.CompanyId == scope.CompanyId && x.Status != "Rascunho").SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0m)));
                kpis.Add(new("Despesas", Money(await db.ExpenseInvoices.Where(x => x.CompanyId == scope.CompanyId).SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0m)));
                kpis.Add(new("A receber", Money(await db.Invoices.Where(x => x.CompanyId == scope.CompanyId && x.Status == "Confirmada").SumAsync(x => (decimal?)(x.Amount - x.AmountPaid), cancellationToken) ?? 0m)));
                break;
            default:
                throw new ErpValidationException("Painel não reconhecido.");
        }

        var overdueInvoices = await db.ExpenseInvoices.CountAsync(x => x.CompanyId == scope.CompanyId && x.Status != "Paga" && x.DueDate < DateOnly.FromDateTime(DateTime.Today), cancellationToken);
        if (overdueInvoices > 0)
            attention.Add($"{overdueInvoices} factura(s) de despesa vencida(s).");
        return new(moduleKey, kpis, attention);
    }

    public async Task CreateExpenseInvoiceAsync(ExpenseInvoice input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("pagamentos-fornecedores", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        if (!await db.Suppliers.AnyAsync(x => x.Id == input.SupplierId && x.CompanyId == scope.CompanyId, cancellationToken))
            throw new ErpValidationException("Seleccione um fornecedor válido.");
        input.Reference = Required(input.Reference, "A referência da factura é obrigatória.");
        input.Description = Required(input.Description, "A descrição da factura é obrigatória.");
        if (input.Amount <= 0m || input.DueDate < input.IssueDate)
            throw new ErpValidationException("O valor deve ser positivo e a data limite não pode anteceder a emissão.");
        if (await db.ExpenseInvoices.AnyAsync(x => x.CompanyId == scope.CompanyId && x.Reference == input.Reference, cancellationToken))
            throw new ErpValidationException("Já existe uma factura de despesa com esta referência.");
        input.CompanyId = scope.CompanyId;
        input.AmountPaid = 0m;
        input.Status = "Pendente";
        var company = await db.Companies.SingleAsync(x => x.Id == scope.CompanyId, cancellationToken);
        input.ExpenseAccount = company.ExpenseAccount;
        input.PayablesAccount = company.PayablesAccount;
        input.AccountingPosted = !string.IsNullOrWhiteSpace(input.ExpenseAccount) && !string.IsNullOrWhiteSpace(input.PayablesAccount);
        db.ExpenseInvoices.Add(input);
        if (input.AccountingPosted)
        {
            db.JournalEntries.Add(new JournalEntry
            {
                CompanyId = scope.CompanyId,
                Description = $"Factura de despesa {input.Reference}",
                DebitAccount = input.ExpenseAccount!,
                CreditAccount = input.PayablesAccount!,
                Amount = input.Amount,
                OriginType = "Factura de despesa",
                OriginId = input.Id,
                UserId = scope.UserId,
                EntryDate = input.IssueDate
            });
        }
        AddAudit(db, scope, "Criação", "Factura de despesa", input.Id, $"{input.Reference} · {input.Amount:N2} Kz.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task PayExpenseInvoiceAsync(Guid invoiceId, decimal amount, DateOnly date, string reference, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("pagamentos-fornecedores", true, cancellationToken);
        if (amount <= 0m)
            throw new ErpValidationException("O pagamento tem de ser superior a zero.");
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var invoice = await db.ExpenseInvoices.SingleOrDefaultAsync(x => x.Id == invoiceId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Factura de despesa não encontrada.");
        if (amount > invoice.Amount - invoice.AmountPaid)
            throw new ErpValidationException("O pagamento excede o saldo da factura.");
        invoice.AmountPaid += amount;
        invoice.Status = invoice.AmountPaid == invoice.Amount ? "Paga" : "Pendente";
        var payment = new SupplierPayment
        {
            CompanyId = scope.CompanyId,
            ExpenseInvoiceId = invoice.Id,
            Amount = amount,
            Date = date,
            Reference = Required(reference, "A referência do pagamento é obrigatória.")
        };
        db.SupplierPayments.Add(payment);
        var company = await db.Companies.SingleAsync(x => x.Id == scope.CompanyId, cancellationToken);
        if (!string.IsNullOrWhiteSpace(company.CashAccount) && !string.IsNullOrWhiteSpace(invoice.PayablesAccount))
        {
            db.JournalEntries.Add(new JournalEntry
            {
                CompanyId = scope.CompanyId,
                Description = $"Pagamento {payment.Reference} — {invoice.Reference}",
                DebitAccount = invoice.PayablesAccount!,
                CreditAccount = company.CashAccount,
                Amount = amount,
                OriginType = "Pagamento a fornecedor",
                OriginId = payment.Id,
                UserId = scope.UserId,
                EntryDate = date
            });
        }
        AddAudit(db, scope, "Pagamento", "Factura de despesa", invoice.Id, $"{amount:N2} Kz pago.");
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task CreateBackToBackContractAsync(BackToBackContract input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("subcontratados", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var customerInvoice = await db.Invoices.SingleOrDefaultAsync(x => x.Id == input.CustomerInvoiceId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Seleccione uma factura do cliente válida.");
        var expenseInvoice = await db.ExpenseInvoices.SingleOrDefaultAsync(x => x.Id == input.ExpenseInvoiceId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Seleccione uma factura de despesa válida.");
        if (customerInvoice.AmountPaid < customerInvoice.Amount || customerInvoice.Status != "Liquidada")
            throw new ErpValidationException("O pagamento do cliente deve estar integralmente recebido antes de libertar o subcontratado.");
        if (expenseInvoice.SupplierId != input.SupplierId)
            throw new ErpValidationException("O fornecedor indicado deve corresponder à factura de despesa.");
        if (input.Amount <= 0m || input.Amount > expenseInvoice.Amount)
            throw new ErpValidationException("O valor back-to-back deve ser positivo e não pode exceder a factura de despesa.");
        if (await db.BackToBackContracts.AnyAsync(x => x.CompanyId == scope.CompanyId && x.Reference == input.Reference, cancellationToken))
            throw new ErpValidationException("Já existe um contrato back-to-back com esta referência.");
        input.CompanyId = scope.CompanyId;
        input.Reference = Required(input.Reference, "A referência do contrato é obrigatória.");
        input.Status = "Liberado";
        db.BackToBackContracts.Add(input);
        AddAudit(db, scope, "Libertação", "Subcontratado back-to-back", input.Id, $"Recebimento do cliente confirmado para {input.Reference}.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task SetBackToBackPaidAsync(Guid contractId, bool isPaid, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("subcontratados", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var contract = await db.BackToBackContracts.SingleOrDefaultAsync(x => x.Id == contractId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Contrato back-to-back não encontrado.");
        if (isPaid && contract.Status != "Liberado")
            throw new ErpValidationException("Só contratos libertados podem ser pagos.");
        contract.Status = isPaid ? "Pago" : "Liberado";
        AddAudit(db, scope, isPaid ? "Pagamento" : "Reabertura", "Subcontratado back-to-back", contract.Id, contract.Reference);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddWorkOrderLineAsync(WorkOrderLine input, CancellationToken cancellationToken = default)
    {
        await EnsureModulePermissionAsync("manutencao", true, cancellationToken);
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var order = await db.WorkOrders.SingleOrDefaultAsync(x => x.Id == input.WorkOrderId && x.CompanyId == scope.CompanyId, cancellationToken)
            ?? throw new ErpValidationException("Ordem de manutenção não encontrada.");
        if (input.SupplierId.HasValue && !await db.Suppliers.AnyAsync(
                x => x.Id == input.SupplierId && x.CompanyId == scope.CompanyId, cancellationToken))
            throw new ErpValidationException("Fornecedor indicado não pertence à empresa.");
        if (input.Type is not ("Peça" or "Serviço") || string.IsNullOrWhiteSpace(input.Description) || input.Quantity <= 0m || input.UnitCost < 0m)
            throw new ErpValidationException("Indique tipo, descrição, quantidade positiva e custo não negativo.");
        input.CompanyId = scope.CompanyId;
        input.Description = input.Description.Trim();
        db.WorkOrderLines.Add(input);
        order.Cost += input.Quantity * input.UnitCost;
        AddAudit(db, scope, "Detalhe", "Ordem de manutenção", order.Id, $"{input.Type}: {input.Description}");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<AccountingReport> GetAccountingReportAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default)
    {
        if (to < from)
            throw new ErpValidationException("O fim do período não pode anteceder o início.");
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var entries = await db.JournalEntries.AsNoTracking()
            .Where(x => x.CompanyId == scope.CompanyId && x.EntryDate >= from && x.EntryDate <= to)
            .OrderBy(x => x.EntryDate).ThenBy(x => x.CreatedAt)
            .Select(x => new AccountingPeriodRow(x.EntryDate, x.Description, x.DebitAccount, x.CreditAccount, x.Amount, x.OriginType))
            .ToListAsync(cancellationToken);
        var balances = entries.SelectMany(x => new[]
        {
            new { Account = x.DebitAccount, Debit = x.Amount, Credit = 0m },
            new { Account = x.CreditAccount, Debit = 0m, Credit = x.Amount }
        }).GroupBy(x => x.Account).Select(x => new AccountingBalanceRow(x.Key, x.Sum(y => y.Debit), x.Sum(y => y.Credit)))
            .OrderBy(x => x.Account).ToArray();
        return new(entries, balances);
    }

    public async Task<IReadOnlyList<UserModulePermission>> GetUserModulePermissionsAsync(CancellationToken cancellationToken = default)
    {
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        if (!await IsCompanyOwnerAsync(db, scope.UserId, cancellationToken))
            throw new UnauthorizedAccessException("Só a administração pode gerir permissões.");
        return await db.UserModulePermissions.AsNoTracking().Where(x => x.CompanyId == scope.CompanyId).ToListAsync(cancellationToken);
    }

    public async Task SetUserModulePermissionAsync(string userId, string moduleKey, bool canView, bool canEdit, CancellationToken cancellationToken = default)
    {
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        if (!await IsCompanyOwnerAsync(db, scope.UserId, cancellationToken))
            throw new UnauthorizedAccessException("Só a administração pode gerir permissões.");
        if (!ModuleKeys.Contains(moduleKey, StringComparer.OrdinalIgnoreCase))
            throw new ErpValidationException("Módulo inválido.");
        if (!await db.Users.AnyAsync(x => x.Id == userId && x.CompanyId == scope.CompanyId, cancellationToken))
            throw new ErpValidationException("Utilizador não pertence à empresa.");
        var permission = await db.UserModulePermissions.SingleOrDefaultAsync(
            x => x.CompanyId == scope.CompanyId && x.UserId == userId && x.ModuleKey == moduleKey, cancellationToken);
        if (permission is null)
        {
            permission = new UserModulePermission { CompanyId = scope.CompanyId, UserId = userId, ModuleKey = moduleKey };
            db.UserModulePermissions.Add(permission);
        }
        permission.CanView = canView;
        permission.CanEdit = canEdit && canView;
        AddAudit(db, scope, "Permissões", "Utilizador", Guid.Parse(userId.Length == 36 ? userId : Guid.Empty.ToString()), $"Permissões de {moduleKey} actualizadas.");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> CanAccessModuleAsync(string moduleKey, CancellationToken cancellationToken = default)
    {
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        if (await IsCompanyOwnerAsync(db, scope.UserId, cancellationToken))
            return true;
        return await db.UserModulePermissions.AsNoTracking().AnyAsync(
            x => x.CompanyId == scope.CompanyId && x.UserId == scope.UserId && x.ModuleKey == moduleKey && x.CanView,
            cancellationToken);
    }

    public async Task<bool> CanEditModuleAsync(string moduleKey, CancellationToken cancellationToken = default)
    {
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        if (await IsCompanyOwnerAsync(db, scope.UserId, cancellationToken))
            return true;
        return await db.UserModulePermissions.AsNoTracking().AnyAsync(
            x => x.CompanyId == scope.CompanyId && x.UserId == scope.UserId && x.ModuleKey == moduleKey && x.CanEdit,
            cancellationToken);
    }

    private async Task EnsureModulePermissionAsync(string moduleKey, bool edit, CancellationToken cancellationToken)
    {
        var scope = await GetScopeAsync(cancellationToken);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        if (await IsCompanyOwnerAsync(db, scope.UserId, cancellationToken))
            return;
        var permission = await db.UserModulePermissions.AsNoTracking().SingleOrDefaultAsync(
            x => x.CompanyId == scope.CompanyId && x.UserId == scope.UserId && x.ModuleKey == moduleKey,
            cancellationToken);
        if (permission is null || !permission.CanView || (edit && !permission.CanEdit))
            throw new UnauthorizedAccessException("Não tem permissão para este módulo.");
    }

    private static string Money(decimal amount) =>
        string.Format(System.Globalization.CultureInfo.GetCultureInfo("pt-PT"), "{0:N2} Kz", amount);
}
