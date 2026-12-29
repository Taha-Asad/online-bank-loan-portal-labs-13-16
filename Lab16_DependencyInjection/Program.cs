using Lab16_DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

Console.WriteLine("============================================================");
Console.WriteLine("  LAB 16: DEPENDENCY INJECTION (DI) DESIGN PATTERN IN C#");
Console.WriteLine("  Case Study: Online Bank Loan Portal (ASP.NET Core DI)");
Console.WriteLine("============================================================\n");

// 1. Register services with Singleton, Scoped, and Transient lifetimes
Console.WriteLine("--- [1] DI Container with EmailNotificationService ---");
var services = new ServiceCollection();
services.AddSingleton<ILoanRepository, InMemoryLoanRepository>();
services.AddScoped<IRequestContext, RequestAuditContext>();
services.AddScoped<INotificationService, EmailNotificationService>();
services.AddTransient<IEncryptionService, Aes256EncryptionService>();
services.AddTransient<LoanPortalService>();

using (ServiceProvider provider = services.BuildServiceProvider())
{
    // Scope 1: two resolutions within the same scope
    using (var scope1 = provider.CreateScope())
    {
        Console.WriteLine("Scope 1 (Request A):");
        var svc1a = scope1.ServiceProvider.GetRequiredService<LoanPortalService>();
        var svc1b = scope1.ServiceProvider.GetRequiredService<LoanPortalService>();
        svc1a.SubmitApplication("OBLP-3001", "Sara Ali", "sara@mail.test", "Car Loan", 1_500_000m, "cnic_sara.pdf");
        svc1b.SubmitApplication("OBLP-3002", "Hamza Raza", "hamza@mail.test", "Bike Loan", 320_000m, "cnic_hamza.pdf");
    }

    // Scope 2: new Scoped ID, same Singleton ID, new Transient ID
    using (var scope2 = provider.CreateScope())
    {
        Console.WriteLine("\nScope 2 (Request B):");
        var svc2 = scope2.ServiceProvider.GetRequiredService<LoanPortalService>();
        svc2.SubmitApplication("OBLP-3003", "Ayesha Noor", "ayesha@mail.test", "House Loan", 18_000_000m, "deed_ayesha.pdf");
    }

    var repo = provider.GetRequiredService<ILoanRepository>();
    Console.WriteLine($"\nSingleton Repository Total Records Persisted: {repo.GetAll().Count}");
}

// 2. Swapping implementation without modifying LoanPortalService (DIP)
Console.WriteLine("\n--- [2] Swapping Dependency: Email -> SMS Gateway (Zero Business-Logic Edits) ---");
var smsServices = new ServiceCollection();
smsServices.AddSingleton<ILoanRepository, InMemoryLoanRepository>();
smsServices.AddScoped<IRequestContext, RequestAuditContext>();
smsServices.AddScoped<INotificationService, SmsNotificationService>();
smsServices.AddTransient<IEncryptionService, Aes256EncryptionService>();
smsServices.AddTransient<LoanPortalService>();

using (ServiceProvider smsProvider = smsServices.BuildServiceProvider())
using (var scope = smsProvider.CreateScope())
{
    var portal = scope.ServiceProvider.GetRequiredService<LoanPortalService>();
    portal.SubmitApplication("OBLP-3004", "Bilal Tariq", "+92-300-5550199", "Monetary Loan", 500_000m, "salary_bilal.pdf");
}
