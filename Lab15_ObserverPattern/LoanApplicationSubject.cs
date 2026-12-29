namespace Lab15_ObserverPattern;

/// <summary>
/// Concrete Subject representing a Loan Application whose state machine
/// broadcasts transitions to all subscribed observers (UC-08, UC-09, UC-11, UC-12).
/// </summary>
public sealed class LoanApplicationSubject : ILoanSubject
{
    private readonly List<ILoanObserver> _observers = [];

    public string ApplicationRef { get; }
    public string CustomerName { get; }
    public string ProductName { get; }
    public decimal RequestedAmount { get; }
    public string Status { get; private set; } = "Draft";

    public LoanApplicationSubject(string applicationRef, string customerName, string productName, decimal requestedAmount)
    {
        ApplicationRef = applicationRef;
        CustomerName = customerName;
        ProductName = productName;
        RequestedAmount = requestedAmount;
    }

    public void Attach(ILoanObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
            Console.WriteLine($"  [+] Attached Observer: {observer.ObserverName}");
        }
    }

    public void Detach(ILoanObserver observer)
    {
        if (_observers.Remove(observer))
        {
            Console.WriteLine($"  [-] Detached Observer: {observer.ObserverName}");
        }
    }

    public void Notify(LoanStatusEvent statusEvent)
    {
        foreach (var observer in _observers)
        {
            observer.OnStatusChanged(statusEvent);
        }
    }

    public void TransitionTo(string newStatus, string remarks)
    {
        string previous = Status;
        Status = newStatus;
        Console.WriteLine($"\n>>> State Transition [{ApplicationRef}]: {previous} -> {newStatus}");
        var evt = new LoanStatusEvent(ApplicationRef, CustomerName, ProductName, previous, newStatus, remarks, DateTime.UtcNow);
        Notify(evt);
    }
}
