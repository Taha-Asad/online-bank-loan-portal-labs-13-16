namespace Lab16_DependencyInjection;

/// <summary>
/// High-level business service depending strictly on abstractions injected
/// through its constructor (Dependency Inversion Principle).
/// </summary>
public sealed class LoanPortalService
{
    private readonly ILoanRepository _repository;
    private readonly IEncryptionService _encryption;
    private readonly INotificationService _notifications;
    private readonly IRequestContext _context;

    public LoanPortalService(
        ILoanRepository repository,
        IEncryptionService encryption,
        INotificationService notifications,
        IRequestContext context)
    {
        _repository = repository;
        _encryption = encryption;
        _notifications = notifications;
        _context = context;
    }

    public LoanRecord SubmitApplication(string appRef, string customer, string contact, string product, decimal amount, string docFile)
    {
        Console.WriteLine($"  [{_context.CorrelationId}] Processing {appRef} via {_notifications.ChannelName}");
        Console.WriteLine($"    Lifetimes -> Repo(Singleton)={_repository.InstanceId.ToString()[..8]} | " +
                          $"Ctx(Scoped)={_context.InstanceId.ToString()[..8]} | " +
                          $"Enc(Transient)={_encryption.InstanceId.ToString()[..8]}");

        string encrypted = _encryption.Encrypt(docFile);
        var record = new LoanRecord(appRef, customer, product, amount, encrypted, "Pending");
        _repository.Save(record);
        _notifications.Send(contact, $"Application {appRef} for {product} (PKR {amount:N0}) saved as Pending.");
        return record;
    }
}
