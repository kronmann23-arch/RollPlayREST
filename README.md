# RollPlayREST
## Run

Needs the .NET 10 SDK and SQL Server (LocalDB on Windows by default).

```bash
dotnet build RollPlayREST.slnx
dotnet test RollPlayREST.slnx
dotnet run --project RollPlayREST --launch-profile http
```

The API runs on `http://localhost:5077`, with Swagger at `/swagger`. Migrations run on startup. Tests need no database.

Without LocalDB, run SQL Server in Docker and override the connection string:

```bash
docker run -d --name rollplay-sql -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD='Dev_Passw0rd!' -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
export ConnectionStrings__DefaultConnection='Server=localhost,1433;Database=RollPlayREST;User Id=sa;Password=Dev_Passw0rd!;TrustServerCertificate=True'
```

New migration: `dotnet ef migrations add <Name> --project RollPlayREST`

## Configuration

- `ConnectionStrings:DefaultConnection`: LocalDB by default.
- `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`: required at startup; the key must be at least 32 characters.
- `Cors:AllowedOrigins`: the frontend URLs.

In Azure, use double underscores: `Jwt__Key`.

## Endpoints

| Method | Path |
| --- | --- |
| GET, POST | `/api/DiceGame` |
| GET | `/api/DiceGame/{id}` |
| GET, POST | `/api/DiceRoll` |
| POST | `/api/Auth/register`, `/api/Auth/login`, `/api/Auth/logout` |

## Deployment

A push to `master` runs the tests and deploys to Azure App Service.
