namespace Lab14_FactoryPattern;

/// <summary>
/// 1. Simple Factory: centralizes instantiation of all 6 loan categories.
/// </summary>
public static class LoanProductFactory
{
    public static ILoanProduct Create(string category) => category.Trim().ToLowerInvariant() switch
    {
        "car" => new CarLoan(),
        "bike" => new BikeLoan(),
        "house" => new HouseLoan(),
        "property" => new PropertyLoan(),
        "businessassets" or "business assets" => new BusinessAssetLoan(),
        "monetary" => new MonetaryLoan(),
        _ => throw new ArgumentException($"Unsupported loan category: '{category}'.")
    };
}

/// <summary>
/// 2. GoF Factory Method: abstract creator delegates concrete product creation
/// to specialized Retail and Commercial creators without coupling client code.
/// </summary>
public abstract class LoanApplicationCreator
{
    public abstract ILoanProduct CreateLoanProduct(string subtype);

    public string GenerateQuote(string customerName, string subtype, decimal amount, int tenureMonths)
    {
        ILoanProduct product = CreateLoanProduct(subtype);
        var (isValid, message) = product.ValidateRequest(amount, tenureMonths);
        if (!isValid)
            return $"[REJECTED QUOTE] {customerName} | {product.Name} -> {message}";

        decimal emi = product.CalculateMonthlyEmi(amount, tenureMonths);
        return $"[APPROVED QUOTE] {customerName} | {product.Name} ({product.AnnualInterestRate}%) | " +
               $"PKR {amount:N0} for {tenureMonths}m -> EMI: PKR {emi:N2} | Docs: {string.Join(", ", product.RequiredDocuments)}";
    }
}

public sealed class RetailLoanCreator : LoanApplicationCreator
{
    public override ILoanProduct CreateLoanProduct(string subtype) => subtype.Trim().ToLowerInvariant() switch
    {
        "car" => new CarLoan(),
        "bike" => new BikeLoan(),
        "house" => new HouseLoan(),
        "monetary" => new MonetaryLoan(),
        _ => throw new ArgumentException($"'{subtype}' is not a Retail loan product.")
    };
}

public sealed class CommercialLoanCreator : LoanApplicationCreator
{
    public override ILoanProduct CreateLoanProduct(string subtype) => subtype.Trim().ToLowerInvariant() switch
    {
        "property" => new PropertyLoan(),
        "businessassets" => new BusinessAssetLoan(),
        _ => throw new ArgumentException($"'{subtype}' is not a Commercial loan product.")
    };
}
