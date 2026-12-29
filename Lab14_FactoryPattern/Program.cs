using Lab14_FactoryPattern;

Console.WriteLine("============================================================");
Console.WriteLine("  LAB 14: FACTORY DESIGN PATTERN IN C#");
Console.WriteLine("  Case Study: Online Bank Loan Portal (FR-2.1 Catalog)");
Console.WriteLine("============================================================\n");

// 1. Simple Factory creating all 6 SRS loan categories
Console.WriteLine("--- [1] Simple Factory: Creating All 6 SRS Loan Products ---");
string[] categories = ["Car", "Bike", "House", "Property", "BusinessAssets", "Monetary"];

foreach (string cat in categories)
{
    ILoanProduct product = LoanProductFactory.Create(cat);
    Console.WriteLine($"  {product.Category,-15} | {product.Name,-28} | Rate: {product.AnnualInterestRate,5:F2}% | Max: PKR {product.MaxAmount,12:N0} | Max Tenure: {product.MaxTenureMonths,3}m");
}

// 2. GoF Factory Method: Retail vs Commercial Creators
Console.WriteLine("\n--- [2] GoF Factory Method: Retail & Commercial Creators ---");
LoanApplicationCreator retailCreator = new RetailLoanCreator();
LoanApplicationCreator commercialCreator = new CommercialLoanCreator();

Console.WriteLine(retailCreator.GenerateQuote("Sara Ali", "Car", 1_800_000m, 48));
Console.WriteLine(retailCreator.GenerateQuote("Bilal Raza", "Bike", 650_000m, 24));
Console.WriteLine(commercialCreator.GenerateQuote("Apex Textiles Ltd.", "BusinessAssets", 15_000_000m, 60));
Console.WriteLine(commercialCreator.GenerateQuote("Crescent Holdings", "Property", 40_000_000m, 120));

// 3. Invalid category handling
Console.WriteLine("\n--- [3] Invalid Category Guard ---");
try
{
    LoanProductFactory.Create("CryptoLoan");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"  Factory Guard Triggered: {ex.Message}");
}
