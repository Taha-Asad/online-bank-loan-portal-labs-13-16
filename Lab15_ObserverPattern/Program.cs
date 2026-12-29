using Lab15_ObserverPattern;

Console.WriteLine("============================================================");
Console.WriteLine("  LAB 15: OBSERVER DESIGN PATTERN IN C#");
Console.WriteLine("  Case Study: Online Bank Loan Portal (Status Broadcast)");
Console.WriteLine("============================================================\n");

var application = new LoanApplicationSubject("OBLP-2041", "Sara Ali", "Car Loan", 1_500_000m);

var adminObserver = new AdminAlertObserver();
var officerObserver = new LoanOfficerObserver();
var customerObserver = new CustomerStatusObserver();
var auditObserver = new AuditLogObserver();

Console.WriteLine("--- [1] Subscribing Observers ---");
application.Attach(adminObserver);
application.Attach(officerObserver);
application.Attach(customerObserver);
application.Attach(auditObserver);

// Lifecycle transitions
application.TransitionTo("Pending", "Customer submitted application with AES-256 encrypted CNIC & Salary Slip.");
application.TransitionTo("Under Review", "Admin assigned Loan Officers Ayesha Khan & Bilal Ahmed.");
application.TransitionTo("Approved", "Both officers approved (Dual-Verification passed).");

// Dynamic detachment at runtime
Console.WriteLine("\n--- [2] Runtime Detachment (Unsubscribing AdminAlertObserver) ---");
application.Detach(adminObserver);

var revisionApp = new LoanApplicationSubject("OBLP-2042", "Usman Tariq", "House Loan", 12_000_000m);
revisionApp.Attach(customerObserver);
revisionApp.Attach(auditObserver);
revisionApp.TransitionTo("Requires Revision", "Officer #2 requested updated 6-month bank statement.");

Console.WriteLine($"\n--- [3] Total Immutable Audit Entries Recorded: {auditObserver.Entries.Count} ---");
