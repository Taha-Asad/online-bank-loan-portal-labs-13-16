namespace Lab14_FactoryPattern;

public abstract class LoanProductBase : ILoanProduct
{
    public abstract string Category { get; }
    public abstract string Name { get; }
    public abstract decimal AnnualInterestRate { get; }
    public abstract decimal MaxAmount { get; }
    public abstract int MaxTenureMonths { get; }
    public abstract IReadOnlyList<string> RequiredDocuments { get; }

    public decimal CalculateMonthlyEmi(decimal principal, int tenureMonths)
    {
        double r = (double)AnnualInterestRate / 1200.0;
        double growth = Math.Pow(1 + r, tenureMonths);
        return Math.Round(principal * (decimal)(r * growth / (growth - 1)), 2);
    }

    public (bool IsValid, string Message) ValidateRequest(decimal amount, int tenureMonths)
    {
        if (amount <= 0 || amount > MaxAmount)
            return (false, $"Amount PKR {amount:N0} exceeds {Name} limit (Max: PKR {MaxAmount:N0}).");
        if (tenureMonths <= 0 || tenureMonths > MaxTenureMonths)
            return (false, $"Tenure {tenureMonths}m exceeds {Name} limit (Max: {MaxTenureMonths}m).");
        return (true, "Eligible for dual-verification review.");
    }
}

public sealed class CarLoan : LoanProductBase
{
    public override string Category => "Car";
    public override string Name => "Auto Finance - Car Loan";
    public override decimal AnnualInterestRate => 12.50m;
    public override decimal MaxAmount => 6_000_000m;
    public override int MaxTenureMonths => 60;
    public override IReadOnlyList<string> RequiredDocuments => ["CNIC", "Salary Slip", "Vehicle Quotation"];
}

public sealed class BikeLoan : LoanProductBase
{
    public override string Category => "Bike";
    public override string Name => "Two-Wheeler - Bike Loan";
    public override decimal AnnualInterestRate => 14.00m;
    public override decimal MaxAmount => 500_000m;
    public override int MaxTenureMonths => 36;
    public override IReadOnlyList<string> RequiredDocuments => ["CNIC", "Salary Slip"];
}

public sealed class HouseLoan : LoanProductBase
{
    public override string Category => "House";
    public override string Name => "Home Mortgage - House Loan";
    public override decimal AnnualInterestRate => 10.50m;
    public override decimal MaxAmount => 50_000_000m;
    public override int MaxTenureMonths => 240;
    public override IReadOnlyList<string> RequiredDocuments => ["CNIC", "Tax Return", "Property Title Deed"];
}

public sealed class PropertyLoan : LoanProductBase
{
    public override string Category => "Property";
    public override string Name => "Commercial Property Loan";
    public override decimal AnnualInterestRate => 11.75m;
    public override decimal MaxAmount => 75_000_000m;
    public override int MaxTenureMonths => 180;
    public override IReadOnlyList<string> RequiredDocuments => ["CNIC", "Bank Statement", "Valuation Report"];
}

public sealed class BusinessAssetLoan : LoanProductBase
{
    public override string Category => "BusinessAssets";
    public override string Name => "SME Business Assets Loan";
    public override decimal AnnualInterestRate => 13.25m;
    public override decimal MaxAmount => 25_000_000m;
    public override int MaxTenureMonths => 84;
    public override IReadOnlyList<string> RequiredDocuments => ["CNIC", "NTN Certificate", "Audited Financials"];
}

public sealed class MonetaryLoan : LoanProductBase
{
    public override string Category => "Monetary";
    public override string Name => "Personal Monetary Loan";
    public override decimal AnnualInterestRate => 16.50m;
    public override decimal MaxAmount => 2_000_000m;
    public override int MaxTenureMonths => 48;
    public override IReadOnlyList<string> RequiredDocuments => ["CNIC", "6-Month Bank Statement"];
}
