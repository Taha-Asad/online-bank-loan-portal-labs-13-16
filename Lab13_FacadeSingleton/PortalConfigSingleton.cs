using System.Collections.Concurrent;

namespace Lab13_FacadeSingleton;

/// <summary>
/// Thread-safe Singleton holding global Online Bank Loan Portal configuration
/// and a centralized audit log (NFR-2.2, NFR-2.3, FR-4.2).
/// </summary>
public sealed class PortalConfigSingleton
{
    private static readonly Lazy<PortalConfigSingleton> _instance =
        new(() => new PortalConfigSingleton(), LazyThreadSafetyMode.ExecutionAndPublication);

    private readonly ConcurrentQueue<string> _auditLog = new();

    public Guid InstanceId { get; } = Guid.NewGuid();
    public string PortalName { get; } = "Online Bank Loan Portal";
    public int JwtExpiryMinutes { get; } = 15;
    public int RequiredLoanOfficers { get; } = 2;
    public int AesKeySizeBits { get; } = 256;
    public double MaxUploadSeconds { get; } = 2.5;

    private PortalConfigSingleton()
    {
        RecordAudit($"PortalConfigSingleton initialized (InstanceId={InstanceId.ToString()[..8]}).");
    }

    public static PortalConfigSingleton Instance => _instance.Value;

    public void RecordAudit(string message)
    {
        _auditLog.Enqueue($"[{DateTime.UtcNow:HH:mm:ss}] {message}");
    }

    public IReadOnlyList<string> GetAuditLog() => _auditLog.ToArray();
}
