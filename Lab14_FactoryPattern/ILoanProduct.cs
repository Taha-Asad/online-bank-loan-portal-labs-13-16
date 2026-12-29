namespace Lab14_FactoryPattern;

/// <summary>
/// Common product contract implemented by all six Online Bank Loan Portal
/// loan categories (FR-2.1: Car, Bike, House, Property, Business Assets, Monetary).
/// </summary>
public interface ILoanProduct
{
    string Category { get; }
    string Name { get; }
    decimal AnnualInterestRate { get; }
    decimal MaxAmount { get; }
    int MaxTenureMonths { get; }
    IReadOnlyList<string> RequiredDocuments { get; }

    decimal CalculateMonthlyEmi(decimal principal, int tenureMonths);
    (bool IsValid, string Message) ValidateRequest(decimal amount, int tenureMonths);
}
