# Online Bank Loan Portal — Design Patterns Labs (Labs 13–16)

**Course**: Software Engineering & Object-Oriented Programming  
**Submitted By**: Khair Muhammad Hamza  
**Submitted To**: Sir Umer Hayyat  
**Department**: Department of Software Engineering Technology  
**Case Study**: Online Bank Loan Portal (continuing from Labs 01–12)

## Labs Included

| Lab | Title | Project Folder | Key Pattern Concepts |
| :--- | :--- | :--- | :--- |
| **Lab 13** | Facade and Singleton Design Patterns in C# | `Lab13_FacadeSingleton/` | Thread-safe `Lazy<T>` `PortalConfigSingleton` + `LoanApplicationFacade` orchestrating 5 subsystems |
| **Lab 14** | Factory Design Pattern in C# | `Lab14_FactoryPattern/` | `ILoanProduct` hierarchy for all 6 SRS categories (Car, Bike, House, Property, Business Assets, Monetary), Simple Factory & GoF Factory Method |
| **Lab 15** | Observer Design Pattern in C# | `Lab15_ObserverPattern/` | `LoanApplicationSubject` broadcasting transitions to 4 decoupled observers (`Admin`, `Officer`, `Customer`, `Audit`) with runtime `Attach`/`Detach` |
| **Lab 16** | Dependency Injection (DI) Design Pattern in C# | `Lab16_DependencyInjection/` | ASP.NET Core `IServiceCollection` Constructor Injection, `Singleton` / `Scoped` / `Transient` lifetime verification, and Email-to-SMS dependency swap |

## Documentation

- [`Lab_Manual_Labs_13_to_16.docx`](Lab_Manual_Labs_13_to_16.docx) — Complete formatted laboratory manual with UML diagrams, code snapshots, and verified terminal outputs.

## How to Run Locally

Requires [.NET 8+ / .NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project Lab13_FacadeSingleton
dotnet run --project Lab14_FactoryPattern
dotnet run --project Lab15_ObserverPattern
dotnet run --project Lab16_DependencyInjection
```
