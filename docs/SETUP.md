# Local Setup

1. Open `BinStoreScanner.sln` in Visual Studio 2022.
2. Set startup projects: Web + Api.
3. Update `appsettings.Development.json` connection string for LocalDB or SQL Server.
4. Run migrations:
```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project src/BinStoreScanner.Infrastructure --startup-project src/BinStoreScanner.Web
dotnet ef database update --project src/BinStoreScanner.Infrastructure --startup-project src/BinStoreScanner.Web
```
5. Run solution.

API endpoints:
- POST /api/auth/login
- POST /api/scans
- GET /api/scans/{id}
- POST /api/scans/{id}/select-candidate
- GET /api/analytics/overview
- GET /api/analytics/prices
- GET /api/analytics/operations
