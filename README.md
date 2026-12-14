# PointLedger
PointLedger

A backend REST API for managing member points wallets. Admins issue points, members spend and transfer them, and every change is recorded in an immutable ledger.

Built to handle the problems that payment-style systems face:

Immutable ledger: entries are never edited; mistakes are corrected with reversal entries
Atomic transfers: a transfer either fully completes or doesn't happen
Idempotent requests: retries never charge twice
Concurrency safety: simultaneous spends can't overdraw a wallet

Designed for membership communities such as churches, schools, and clubs.

Tech stack: .NET 8, ASP.NET Core Web API, EF Core, SQL Server, JWT, xUnit, Docker, GitHub Actions
