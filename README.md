# BasketIQ

BasketIQ is a shopping intelligence project for supermarkets in Uruguay, starting in Montevideo. Its goal is to help shoppers compare the same product across stores by calculating what they would pay for their chosen quantity and the promotions they qualify for.

For example, a 25% discount on a UYU 140 item brings its price to UYU 105. That beats a UYU 115 offer at another store, provided the shopper qualifies. A discount on the second unit would not help someone buying just one. These prices are illustrative.

## Current status

The ASP.NET Core backend exposes a health check and an OpenAPI document in development. An NUnit integration test verifies the health check. Product search, price comparison, and AI-assisted promotion extraction are planned features.

## Run locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The current backend runs without Docker, PostgreSQL, or AWS credentials.

From the repository root, run the following commands to restore dependencies, build the solution, and start the API.

```sh
dotnet restore backend/BasketIQ.slnx
dotnet build backend/BasketIQ.slnx
dotnet run --project backend/src/BasketIQ.Api --launch-profile http
```

Open [GET /health](http://localhost:5001/health) and expect HTTP `200 OK` with the body `Healthy`. This checks that the API responds. The [OpenAPI document](http://localhost:5001/openapi/v1.json) is available in Development.

## Run tests

Run the following command from the repository root. The integration test uses an in-memory server, so you can stop the API with `Ctrl+C` first.

```sh
dotnet test backend/BasketIQ.slnx
```

## Backend structure

| Directory | Responsibility |
| --- | --- |
| [Api](backend/src/BasketIQ.Api/) | HTTP endpoints and application startup |
| [Application](backend/src/BasketIQ.Application/) | Use case coordination |
| [Domain](backend/src/BasketIQ.Domain/) | Business rules and entities |
| [Infrastructure](backend/src/BasketIQ.Infrastructure/) | Persistence and external integrations |
| [UnitTests](backend/tests/BasketIQ.UnitTests/) | Isolated tests for business logic and use cases |
| [IntegrationTests](backend/tests/BasketIQ.IntegrationTests/) | HTTP behavior across components |

See the [backend guide](backend/README.md) for the technology stack, project layout, and instructions for running integration tests separately.
