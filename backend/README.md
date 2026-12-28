# BasketIQ Backend

## Overview

BasketIQ is designed to help users compare supermarket prices and promotions. The backend is built with ASP.NET Core and .NET 10 to handle HTTP requests and business logic. It follows Clean Architecture to improve maintainability.

## Technology Stack

| Technology             | Purpose                          |
|------------------------|----------------------------------|
| C#                     | Programming language             |
| .NET 10                | Development platform and runtime |
| ASP.NET Core           | Framework for building REST APIs     |
| NUnit                  | Automated testing framework      |
| OpenAPI                | HTTP API specification                |
| WebApplicationFactory  | In-memory integration testing    |

## Project Structure

The current API exposes a health check. The projects below define where business rules, persistence, and external integrations will live as the backend grows.

```text
backend/
├── BasketIQ.slnx
├── README.md
├── src/
│   ├── BasketIQ.Api/
│   ├── BasketIQ.Application/
│   ├── BasketIQ.Domain/
│   └── BasketIQ.Infrastructure/
└── tests/
    ├── BasketIQ.UnitTests/
    └── BasketIQ.IntegrationTests/
```

| Project                   | Responsibility                                                       |
|---------------------------|----------------------------------------------------------------------|
| BasketIQ.Api              | Exposes HTTP endpoints and handles incoming requests.                |
| BasketIQ.Application      | Coordinates application use cases and workflows.                     |
| BasketIQ.Domain           | Defines domain entities and business rules.                          |
| BasketIQ.Infrastructure   | Implements data persistence and integrations with external services. |
| BasketIQ.UnitTests        | Verifies the behavior of individual components in isolation.         |
| BasketIQ.IntegrationTests | Verifies interactions between components and HTTP endpoint behavior. |

## Prerequisites

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) to build, run, and test the backend. Run `dotnet --list-sdks` and look for a `10.0.x` entry.

Use [Git](https://git-scm.com/downloads) to clone the repository. For editing, [Visual Studio Code](https://code.visualstudio.com/) with [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) is optional.

The current API and tests run locally without Docker, PostgreSQL, or AWS credentials.

## Getting Started

From the repository root, enter the backend directory. Run all remaining .NET commands from this directory.

```sh
cd backend
```

### Restore Dependencies

Download the NuGet packages needed by the solution. The first restore requires network access unless the packages are already cached.

```sh
dotnet restore BasketIQ.slnx
```

### Build the Solution

Compile all six projects. The build also restores any missing dependencies automatically.

```sh
dotnet build BasketIQ.slnx
```

### Run the API

```sh
dotnet run --project src/BasketIQ.Api --launch-profile http
```

The `http` profile serves `http://localhost:5001` without HTTPS redirection in Development. The `https` profile redirects HTTP requests to `https://localhost:7265`. Keep the terminal open while checking the API. Press `Ctrl+C` to stop it.

In Development, the [OpenAPI document](http://localhost:5001/openapi/v1.json) is available as JSON. The root path (`/`) returns `404` because the API has no home page.

## Health Check

Open [GET /health](http://localhost:5001/health) in a browser or run this command in a second terminal with curl installed.

```sh
curl -i http://localhost:5001/health
```

Expect HTTP `200 OK` with the plain-text body `Healthy`. This check confirms that the API can respond. It does not check database connectivity or external services.

## Running Tests

From `backend/`, run the full solution's test suite.

```sh
dotnet test BasketIQ.slnx
```

To run only the integration tests, use the following command.

```sh
dotnet test tests/BasketIQ.IntegrationTests
```

The integration test starts the API in memory with `WebApplicationFactory` and verifies both the status code and response body of `GET /health`. You can run it with the local server stopped. The unit test project currently contains no test cases.
