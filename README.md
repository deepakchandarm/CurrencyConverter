# Setup Instructions for running the Application Locally

## Prerequisites

- .NET SDK 10.0 or later
- Internet access (required to reach the Frankfurter API)
- Visual Studio 2022 or later / VS Code (optional)

## Running the Application

1. Restore dependencies
	- dotnet restore
2. Build the solution
	- dotnet build
3. Run the application
	- dotnet run

The API will start on the configured port. Swagger UI is available in Development mode at: `https://localhost:7071/swagger`.

## JWT Authentication

- The endpoints are secured using JWT Bearer authentication.
- The endpoint `api\v1\jwt` provides a way to obtain JWT tokens for testing purposes or by hitting the URL:
`https://localhost:7071/api/v1/jwt?role={Role}`
- Role can be `basic`, `standard` or `premium`

## Role Definitions

- `basic`: Access to latest rates only
- `standard`: Access to latest rates and conversion endpoint
- `premium`: Access to all endpoints including historical rates

## Configuration

- The application supports multiple environments using layered configuration files:
	- `appsettings.Development.json`
	- `appsettings.Test.json`
	- `appsettings.Production.json`
- The configuration property `IsExchangeRateMocked` can be set to `true` to use mocked exchange rates for testing purposes.
Setting it to `true` will make the `Factory` to return the `MockExchangeRateProvider` instead of the `FrankfurterExchangeRateProvider`.

## Covereage Report

- The generated report is present in the below directory
	- ./coveragereport/index.html
- Note: **Even after adding runsettings file, the Source Generated and tests could not be properly excluded from the coverage**
- To run coverlet, run the following command:
	- dotnet test CurrencyConverter.Test --collect:"XPlat Code Coverage" --settings "./coverlet.runsettings" --results-directory ./TestResults
- To generate the coverage report, run the following command:
	- reportgenerator -reports:**/coverage.cobertura.xml -targetdir:coveragereport -reporttypes:Html -verbosity:Warning

---

# Assumptions Made
- No persistent database is required for this assignment
- Frankfurter API is the primary and trusted source of exchange rates
- Exchange rate data can be safely cached for short durations
- In-memory caching is sufficient for development and testing environments
- Role-based access control using basic, standard, and premium roles is sufficient
- Horizontal scaling concerns (such as distributed caching) are out of scope for the initial implementation

---

# Possible Future Improvements
- Introduce Redis-backed distributed caching to support horizontal scaling
- Support multiple exchange rate providers with automatic failover
- Add background jobs for proactive cache refresh
- Export metrics and dashboards using Prometheus or similar tools
- Add CI/CD pipeline integration

---

## Features

- Latest, historical, and conversion exchange rates
- API versioning (`v1`, future-ready for `v2+`)
- JWT authentication with role-based access control (RBAC)
- Rate limiting and throttling (role-aware)
- Caching to reduce external API calls
- Resilience with retries and circuit breaker (Polly)
- Structured logging and distributed tracing

---

## API Endpoints (v1)

Base path: `/api/v{version}/rates`

| Endpoint | Method | Access |
|--------|-------|-------|
| `/latest?baseCurrency=EUR` | GET | `basic`, `standard`, `premium` |
| `/convert` | POST | `standard`, `premium` |
| `/historical?baseCurrency=EUR&start=YYYY-MM-DD&end=YYYY-MM-DD` | GET | `premium` |

### Currency Restrictions

The following currencies are **not supported**:
TRY, PLN, THB, MXN

- If any of these are used as input → **400 Bad Request**
- They are always excluded from responses

---

## Security

### Authentication
- JWT Bearer authentication
- Tokens include:
- `client_id`
- `role` (`basic`, `standard`, `premium`)

### Authorization (RBAC)
- Policy-based authorization
- Access controlled per endpoint based on role

---

## Rate Limiting & Throttling

Rate limiting is enforced **per client** (`client_id`) and **per role**:

| Role | Requests / Minute | Queue |
|----|------------------|------|
| basic | 30 | 5 |
| standard | 60 | 10 |
| premium | 120 | 20 |

- Excess requests are throttled via queueing
- Overflow results in **HTTP 429**

---

## Caching

- Exchange rate responses are cached to minimize calls to Frankfurter API
- TTL-based caching
- Implemented via an abstraction (`ICacheService`)
- In-memory cache by default
- Easily replaceable with Redis for horizontal scaling

---

## Resilience & Reliability

- **Polly** is used for:
- Retry with exponential backoff
- Circuit breaker for upstream API failures
- Integrated with `HttpClientFactory`

---

## Observability

### Logging
- Structured logging with **Serilog**
- Logs include:
- Client IP
- ClientId (from JWT)
- HTTP method & endpoint
- Response status & duration

### Tracing
- Distributed tracing via **OpenTelemetry**
- ASP.NET Core + HttpClient instrumentation enabled

---

## API Versioning

- URL segment versioning: `/api/v{version}`
- Implemented using ASP.NET API Versioning
- Swagger UI automatically discovers and separates versions

---

## Testing

### Unit Tests
- Written using **xUnit**
- Core logic covered:
	- Providers
	- Caching
	- Factory selection
	- RBAC policies
	- 90%+ line coverage on business logic

### Integration Tests
- Implemented with `WebApplicationFactory`
- Validates:
	- Authentication & authorization
	- Routing & middleware
	- Validation in Controllers

