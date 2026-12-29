namespace Lab16_DependencyInjection;

/// <summary>Singleton lifetime: shared across all scopes and requests.</summary>
public sealed class InMemoryLoanRepository : ILoanRepository
{
    private readonly List<LoanRecord> _records = [];
    public Guid InstanceId { get; } = Guid.NewGuid();

    public void Save(LoanRecord record) => _records.Add(record);
    public IReadOnlyList<LoanRecord> GetAll() => _records.AsReadOnly();
}

/// <summary>Transient lifetime: brand-new instance created on every resolution.</summary>
public sealed class Aes256EncryptionService : IEncryptionService
{
    public Guid InstanceId { get; } = Guid.NewGuid();
    public string Encrypt(string fileName) => $"AES256-{Math.Abs(fileName.GetHashCode()):X8}";
}

/// <summary>Scoped lifetime: one instance per HTTP/unit-of-work scope.</summary>
public sealed class RequestAuditContext : IRequestContext
{
    public Guid InstanceId { get; } = Guid.NewGuid();
    public string CorrelationId { get; } = $"REQ-{Guid.NewGuid().ToString()[..6].ToUpperInvariant()}";
}

public sealed class EmailNotificationService : INotificationService
{
    public Guid InstanceId { get; } = Guid.NewGuid();
    public string ChannelName => "Email (SMTP)";
    public void Send(string recipient, string message) =>
        Console.WriteLine($"    [{ChannelName}] To: {recipient} -> {message}");
}

public sealed class SmsNotificationService : INotificationService
{
    public Guid InstanceId { get; } = Guid.NewGuid();
    public string ChannelName => "SMS Gateway";
    public void Send(string recipient, string message) =>
        Console.WriteLine($"    [{ChannelName}] To: {recipient} -> {message}");
}
