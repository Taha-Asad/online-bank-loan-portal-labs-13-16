namespace Lab16_DependencyInjection;

public sealed record LoanRecord(string ApplicationRef, string CustomerName, string ProductName, decimal Amount, string EncryptedDoc, string Status);

public interface ILoanRepository
{
    Guid InstanceId { get; }
    void Save(LoanRecord record);
    IReadOnlyList<LoanRecord> GetAll();
}

public interface IEncryptionService
{
    Guid InstanceId { get; }
    string Encrypt(string fileName);
}

public interface INotificationService
{
    Guid InstanceId { get; }
    string ChannelName { get; }
    void Send(string recipient, string message);
}

public interface IRequestContext
{
    Guid InstanceId { get; }
    string CorrelationId { get; }
}
