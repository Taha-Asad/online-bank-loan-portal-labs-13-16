namespace Lab13_FacadeSingleton;

/// <summary>
/// Facade that hides the five Online Bank Loan Portal subsystems behind one
/// cohesive entry point for submitting and evaluating a loan application.
/// </summary>
public sealed class LoanApplicationFacade
{
    private readonly CustomerVerificationService _kyc = new();
    private readonly DocumentEncryptionService _encryption = new();
    private readonly EmiCalculatorService _emi = new();
    private readonly DualVerificationService _dualVerification = new();
    private readonly NotificationService _notifications = new();
    private static int _sequence = 1000;

    public LoanProcessingResult SubmitAndProcessLoan(
        string customerName,
        string email,
        string cnic,
        string productName,
        decimal requestedAmount,
        decimal annualRatePercent,
        int tenureMonths,
        string documentFileName,
        IReadOnlyList<LoanDecision> officerDecisions)
    {
        string appRef = $"OBLP-{Interlocked.Increment(ref _sequence)}";
        var config = PortalConfigSingleton.Instance;
        config.RecordAudit($"--- Facade started workflow for {appRef} ({productName}) ---");

        if (!_kyc.VerifyCustomer(customerName, email, cnic))
        {
            _notifications.Notify(email, $"Application {appRef} rejected: KYC verification failed.");
            return new LoanProcessingResult(appRef, customerName, productName, 0m, "Rejected (KYC)", "N/A");
        }

        string encryptedHash = _encryption.EncryptDocument(documentFileName);
        decimal emi = _emi.CalculateMonthlyEmi(requestedAmount, annualRatePercent, tenureMonths);
        _notifications.Notify("admin@bank.test", $"New pending application {appRef} from {customerName}.");

        string finalStatus = _dualVerification.Evaluate(officerDecisions);
        _notifications.Notify(email, $"Application {appRef} status updated to: {finalStatus}.");

        return new LoanProcessingResult(appRef, customerName, productName, emi, finalStatus, encryptedHash);
    }
}
