# AzPay — Digital Banking & Trading Backend API

AzPay is a **fintech backend API** built with **C# and .NET 8**. It provides the backend foundation for a digital banking and investment platform, covering account management, virtual cards, secure money transfers, credit management, fixed-term deposits, and market-data-backed asset trading.

The project is designed around **Clean / Onion Architecture** and emphasizes secure authentication, validation, data consistency, caching, and automated background processing.

## Core Features

### Banking & Account Management
- Customer account management and banking operations.
- IBAN generation using the **Mod-97 checksum algorithm**.
- Virtual Visa card issuance with **Luhn algorithm** validation.
- Card-to-card transfers protected by OTP verification.

### Credits & Fixed-Term Deposits
- Credit management functionality.
- Fixed-term deposit support.
- Scheduled background jobs for recurring interest calculations and payment reminders.

### Trading & Market Data
- Integration with the **Alpha Vantage REST API** through `HttpClient`.
- Asset and stock-market data integration.
- Backend functionality for trading-related operations.

### Authentication & Security
- JWT Bearer authentication.
- Refresh-token authentication flow.
- Redis-backed token blacklisting.
- Claim-based and policy-based role authorization.
- Two-factor OTP verification for sensitive operations.
- PBKDF2-SHA256 PIN hashing.
- FluentValidation for request validation.
- SMTP-based email service.

### Background Processing & Caching
- Hangfire recurring and scheduled jobs.
- Redis caching with `StackExchange.Redis` and `IDistributedCache`.
- Automated interest-compounding and payment-reminder jobs.

## Technology Stack

| Category | Technologies |
|---|---|
| Language | C# |
| Framework | .NET 8, ASP.NET Core Web API |
| ORM & Identity | Entity Framework Core, ASP.NET Core Identity |
| Database | Microsoft SQL Server |
| Caching | Redis, StackExchange.Redis, IDistributedCache |
| Background Jobs | Hangfire |
| Authentication | JWT, Refresh Tokens |
| Validation | FluentValidation |
| API Documentation | Swagger / OpenAPI, Swashbuckle |
| External Integration | Alpha Vantage REST API, HttpClient |
| Email | SMTP |
| Architecture | Clean Architecture, Onion Architecture |
| Patterns | Repository Pattern, Dependency Injection, DTOs, Pagination |

## Architecture

AzPay follows a layered Clean / Onion Architecture approach to separate business logic from infrastructure concerns.

The solution is organized around the following responsibilities:

- **Domain:** Core business entities and domain rules.
- **Application:** Use cases, business workflows, DTOs, validation, and application abstractions.
- **Infrastructure / Persistence:** Database access, external integrations, caching, email, and background-job implementations.
- **API / Presentation:** HTTP endpoints, authentication middleware, authorization, and API configuration.

> Folder and project names may differ in the solution. Refer to `AzPay.sln` and the `src` directory for the exact project layout.

## Security Design

Security is a central part of AzPay's backend design:

- JWT access-token authentication with refresh-token support.
- Redis-backed token blacklisting.
- Claim- and policy-based authorization.
- OTP verification for sensitive card-to-card transfers.
- PBKDF2-SHA256 hashing for PIN protection.
- Request validation through FluentValidation.

**Important:** This repository is a software project and is not a licensed banking service. Do not use it to handle real customer funds or sensitive production data without independent security review, compliance work, and appropriate financial-service integrations.

## Getting Started
