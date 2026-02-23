# BinStoreScanner (MVP)

Visual Studio-friendly .NET 8 solution for bin-store product scanning with IIS + SQL Server deployment support.

## Solution Layout
- `BinStoreScanner.sln`
- `src/BinStoreScanner.Web` - MVC UI
- `src/BinStoreScanner.Api` - REST API for scans + analytics
- `src/BinStoreScanner.Core` - domain + interfaces
- `src/BinStoreScanner.Infrastructure` - EF Core, Identity, Hangfire, connectors
- `src/BinStoreScanner.MlServicePython` - optional Python ML microservice
- `db` - SQL scripts
- `docs` - architecture, setup, IIS deployment, security

## Run (CLI)
```bash
dotnet restore BinStoreScanner.sln
dotnet build BinStoreScanner.sln
# run API
dotnet run --project src/BinStoreScanner.Api
# run MVC UI
dotnet run --project src/BinStoreScanner.Web
```

## Notes
- Amazon HTML scraping is not used.
- Amazon connector is PA-API scaffold only.
- Seller connectors are pluggable via `ISellerConnector`.
- Pipeline runs async via Hangfire.
