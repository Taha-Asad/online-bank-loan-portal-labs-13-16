namespace Lab15_ObserverPattern;

public sealed class AdminAlertObserver : ILoanObserver
{
    public string ObserverName => "AdminAlertObserver (UC-08)";

    public void OnStatusChanged(LoanStatusEvent e)
    {
        if (e.NewStatus == "Pending")
            Console.WriteLine($"    [Admin Dashboard] ALERT: New pending {e.ProductName} ({e.ApplicationRef}) from {e.CustomerName}. Assign 2 officers.");
        else
            Console.WriteLine($"    [Admin Dashboard] Sync: {e.ApplicationRef} moved to '{e.NewStatus}'.");
    }
}

public sealed class LoanOfficerObserver : ILoanObserver
{
    public string ObserverName => "LoanOfficerObserver (UC-09)";

    public void OnStatusChanged(LoanStatusEvent e)
    {
        if (e.NewStatus == "Under Review")
            Console.WriteLine($"    [Officer Queue]   ACTION: {e.ApplicationRef} assigned for dual-verification. ({e.Remarks})");
    }
}

public sealed class CustomerStatusObserver : ILoanObserver
{
    public string ObserverName => "CustomerStatusObserver (UC-12)";

    public void OnStatusChanged(LoanStatusEvent e)
    {
        Console.WriteLine($"    [Customer Portal] Dear {e.CustomerName}, {e.ApplicationRef} is now '{e.NewStatus}'. Note: {e.Remarks}");
    }
}

public sealed class AuditLogObserver : ILoanObserver
{
    public string ObserverName => "AuditLogObserver (Compliance)";
    public List<string> Entries { get; } = [];

    public void OnStatusChanged(LoanStatusEvent e)
    {
        string entry = $"{e.TimestampUtc:HH:mm:ss} | {e.ApplicationRef} | {e.PreviousStatus} -> {e.NewStatus} | {e.Remarks}";
        Entries.Add(entry);
        Console.WriteLine($"    [Audit Trail]     Logged: {entry}");
    }
}
