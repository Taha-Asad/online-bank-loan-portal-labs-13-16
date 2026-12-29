namespace Lab13_FacadeSingleton;

public sealed record LoanDecision(string OfficerName, bool Approved, string Remarks);

public sealed record LoanProcessingResult(
    string ApplicationRef,
    string CustomerName,
    string ProductName,
    decimal MonthlyEmi,
    string FinalStatus,
    string EncryptedDocHash);

public sealed class CustomerVerificationService
{
    public bool VerifyCustomer(string fullName, string email, string cnic)
    {
        bool valid = !string.IsNullOrWhiteSpace(fullName)
                     && email.Contains('@')
                     && cnic.Length >= 13;
        PortalConfigSingleton.Instance.RecordAudit(
            $"KYC check for {fullName} ({email}): {(valid ? "PASSED" : "FAILED")}");
        return valid;
    }
}

public sealed class DocumentEncryptionService
{
    public string EncryptDocument(string fileName)
    {
        int keyBits = PortalConfigSingleton.Instance.AesKeySizeBits;
        string token = $"AES{keyBits}-{Math.Abs(fileName.GetHashCode()):X8}";
        PortalConfigSingleton.Instance.RecordAudit(
            $"Encrypted '{fileName}' at rest using AES-{keyBits} -> {token}");
        return token;
    }
}

public sealed class EmiCalculatorService
{
    public decimal CalculateMonthlyEmi(decimal principal, decimal annualRatePercent, int tenureMonths)
    {
        double r = (double)annualRatePercent / 1200.0;
        double growth = Math.Pow(1 + r, tenureMonths);
        decimal emi = Math.Round(principal * (decimal)(r * growth / (growth - 1)), 2);
        PortalConfigSingleton.Instance.RecordAudit(
            $"Calculated EMI for PKR {principal:N0} @ {annualRatePercent}% ({tenureMonths}m) = PKR {emi:N2}");
        return emi;
    }
}

public sealed class DualVerificationService
{
    public string Evaluate(IReadOnlyList<LoanDecision> decisions)
    {
        int required = PortalConfigSingleton.Instance.RequiredLoanOfficers;
        int distinctOfficers = decisions.Select(d => d.OfficerName).Distinct(StringComparer.OrdinalIgnoreCase).Count();

        if (distinctOfficers < required)
        {
            PortalConfigSingleton.Instance.RecordAudit(
                $"Dual-verification incomplete: {distinctOfficers}/{required} distinct officers.");
            return "Under Review";
        }

        string status = decisions.All(d => d.Approved) ? "Approved" : "Rejected";
        PortalConfigSingleton.Instance.RecordAudit(
            $"Dual-verification complete ({distinctOfficers} officers) -> Final Status: {status}");
        return status;
    }
}

public sealed class NotificationService
{
    public void Notify(string recipient, string message)
    {
        PortalConfigSingleton.Instance.RecordAudit($"Notification -> [{recipient}]: {message}");
    }
}
