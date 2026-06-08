# AGENTS.md — ElectronicInvoiceV2_API

## Stack
- .NET 8 / C# / ASP.NET Core Web API (single project, no class libs, no test projects)
- SQL Server (primary) + AS400/DB2 via ODBC and iSeries driver
- Dapper (micro-ORM), MailKit (email), Swashbuckle (Swagger, dev only)
- Custom Bearer token auth (not JWT/Identity) — tokens stored in `useraccesstoken` table

## Commands
```bash
dotnet build
dotnet run --launch-profile https   # Swagger opens at /swagger (dev only)
dotnet watch run
```

No linter, formatter, typecheck, test, or CI/CD config exists.

## Key files
| Purpose | Path |
|---|---|
| Entry point | `Program.cs` |
| Project context (read first) | `CONTEXTO_PROYECTO.md` |
| Config (plain-text creds) | `appsettings.json` |
| Controllers | `Controllers/` |
| Business logic (static helpers) | `Helpers/` |
| Models + Dapper queries | `Models/` |
| Auth middleware | `Middleware/TokenAuthenticationMiddleware.cs` |

## Architecture quirks
- **Pattern:** Controller → Static Helper → DataAccess (Dapper). Helpers are static classes, not injectable — not unit-testable.
- **Multi-company:** Subsidiaries (ADAC, SPA, SDM) each have separate table sets (`plyheaderadac`, `plyheaderspa`, etc.). The `obj` param in endpoints selects the company.
- **Auth:** Custom `"Bearer"` scheme. Skip auth via `[AllowAnonymous]` on `/api/Usuario/LoginAD`. Tokens are GUIDs in the DB, validated per request.
- **SQL:** Raw string-interpolated queries via Dapper (potential injection risk). No EF Core, no migrations.
- **Files:** Uploaded ZIPs stored under `Documentos/ZIP/YYYY-MM-DD/`. Generated TXT layouts under `Documentos/CFDI/YYYYMM/`.
- **Scaffold leftover:** `WeatherForecastController` + `WeatherForecast.cs` are unused — delete on sight.

## Known tech debt
- Static helpers (not mockable)
- Credentials in plain text in `appsettings.json`
- `updatePackingListCostUM` endpoint is an incomplete stub
- `validarFactura` endpoint is a stub
- SFTP code disabled (commented out in `FinancesHelper`)
- CORS: `AllowAnyOrigin` + `AllowCredentials` (broken combo, effectively blocks non-local)
- No tests anywhere
- `.github/workflows/` is empty (no CI/CD)
