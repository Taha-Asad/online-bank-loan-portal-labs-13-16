namespace Lab15_ObserverPattern;

public sealed record LoanStatusEvent(
    string ApplicationRef,
    string CustomerName,
    string ProductName,
    string PreviousStatus,
    string NewStatus,
    string Remarks,
    DateTime TimestampUtc);

public interface ILoanObserver
{
    string ObserverName { get; }
    void OnStatusChanged(LoanStatusEvent statusEvent);
}

public interface ILoanSubject
{
    void Attach(ILoanObserver observer);
    void Detach(ILoanObserver observer);
    void Notify(LoanStatusEvent statusEvent);
}
