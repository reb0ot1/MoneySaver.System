# MoneySaver System repository overview

The shared .NET 9 library used by the MoneySaver services. It centralizes web-service startup conventions, authentication/configuration extensions, AutoMapper conventions, result types, health checks, and current-user abstractions.

## Main areas

- `MoneySaver.System.Infrastructure`: application/service registration, web pipeline helpers, configuration, and claims extensions.
- `MoneySaver.System.Models`: mapping marker interfaces and shared mapping profile support.
- `MoneySaver.System.Services`: shared data-service contracts, seeders, and `Result`/`Result<T>` response patterns.
- `MoneySaver.System.Services.Identity`: current-user service abstraction and implementation.

## Important context

Changes here can affect both the data API and Identity service. Keep provider support for SQL Server and PostgreSQL consistent with consuming application configuration and preserve shared authentication and result conventions.

## Technology

.NET 9, ASP.NET Core, Entity Framework Core, JWT authentication, AutoMapper, PostgreSQL and SQL Server provider integrations, and health checks.
