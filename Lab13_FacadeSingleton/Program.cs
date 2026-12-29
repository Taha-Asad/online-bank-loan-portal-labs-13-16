using System.Collections.Concurrent;
using Lab13_FacadeSingleton;

Console.WriteLine("============================================================");
Console.WriteLine("  LAB 13: FACADE AND SINGLETON DESIGN PATTERNS IN C#");
Console.WriteLine("  Case Study: Online Bank Loan Portal");
Console.WriteLine("============================================================\n");

// 1. Verify Singleton identity & thread safety
Console.WriteLine("--- [1] Singleton Pattern Verification ---");
var configA = PortalConfigSingleton.Instance;
var configB = PortalConfigSingleton.Instance;
Console.WriteLine($"Config A InstanceId : {configA.InstanceId}");
Console.WriteLine($"Config B InstanceId : {configB.InstanceId}");
Console.WriteLine($"ReferenceEquals(A,B): {ReferenceEquals(configA, configB)}");
Console.WriteLine($"Portal Policy       : JWT={configA.JwtExpiryMinutes}m | Officers={configA.RequiredLoanOfficers} | AES-{configA.AesKeySizeBits}");

var threadIds = new ConcurrentBag<Guid>();
Parallel.For(0, 8, _ => threadIds.Add(PortalConfigSingleton.Instance.InstanceId));
Console.WriteLine($"Unique Instances across 8 parallel threads: {threadIds.Distinct().Count()}\n");

// 2. Verify Facade Pattern hiding 5 subsystems
Console.WriteLine("--- [2] Facade Pattern Workflow Execution ---");
var facade = new LoanApplicationFacade();

var carLoanResult = facade.SubmitAndProcessLoan(
    customerName: "Sara Ali",
    email: "sara.ali@mail.test",
    cnic: "35202-1234567-2",
    productName: "Car Loan",
    requestedAmount: 1_500_000m,
    annualRatePercent: 12.5m,
    tenureMonths: 36,
    documentFileName: "sara_salary_slip.pdf",
    officerDecisions:
    [
        new LoanDecision("Ayesha Khan", true, "Income verified"),
        new LoanDecision("Bilal Ahmed", true, "CNIC and bank statement verified")
    ]);

var houseLoanResult = facade.SubmitAndProcessLoan(
    customerName: "Usman Tariq",
    email: "usman.tariq@mail.test",
    cnic: "35202-7654321-1",
    productName: "House Loan",
    requestedAmount: 12_000_000m,
    annualRatePercent: 10.5m,
    tenureMonths: 180,
    documentFileName: "usman_property_deed.pdf",
    officerDecisions:
    [
        new LoanDecision("Ayesha Khan", true, "Property valuation accepted"),
        new LoanDecision("Hina Malik", false, "Debt-to-income ratio exceeds policy")
    ]);

Console.WriteLine($"Result 1 -> {carLoanResult.ApplicationRef} | {carLoanResult.CustomerName} | {carLoanResult.ProductName} | EMI: PKR {carLoanResult.MonthlyEmi:N2} | Status: {carLoanResult.FinalStatus}");
Console.WriteLine($"Result 2 -> {houseLoanResult.ApplicationRef} | {houseLoanResult.CustomerName} | {houseLoanResult.ProductName} | EMI: PKR {houseLoanResult.MonthlyEmi:N2} | Status: {houseLoanResult.FinalStatus}\n");

// 3. Print Centralized Audit Trail from Singleton
Console.WriteLine("--- [3] Centralized Singleton Audit Log ---");
foreach (string entry in PortalConfigSingleton.Instance.GetAuditLog())
{
    Console.WriteLine($"  {entry}");
}
