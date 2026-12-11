AzPay — Digital Banking & Trading Backend API | C#, .NET 8, EF Core, SQL Server, Redis, Hangfire, JWT
Engineered a Clean Architecture REST API supporting accounts, cards, credits, fixed-term deposits, and live AlphaVantage asset trading, secured with JWT refresh tokens, Redis token blacklisting, PBKDF2 PIN hashing, and Redis-cached OTP verification, plus Hangfire cron jobs for automated interest compounding and payment reminders.
Frameworks & Libraries: .NET 8, ASP.NET Core Web API, Entity Framework Core, ASP.NET Core Identity, FluentValidation, Hangfire, Swashbuckle (Swagger/OpenAPI)

Databases & Caching: Microsoft SQL Server, Redis (StackExchange.Redis, IDistributedCache)

Architecture & Patterns: Clean / Onion Architecture, Repository Pattern, Dependency Injection, RESTful API Design, DTOs & Pagination, Background Job Scheduling (Cron)

Security & Integrations: JWT Bearer Authentication, Refresh Tokens, Token Blacklisting Middleware, Claim- & Policy-Based RBAC, PBKDF2-SHA256 Hashing, 2FA OTP Verification, AlphaVantage REST API (HttpClient), SMTP Email Service
AzPay — Fintech Banking, Payments & Trading API
Built a multi-layered .NET 8 banking and investment backend featuring Mod-97 IBAN generation, Luhn-validated virtual Visa card issuance, Redis-backed 2FA OTP card-to-card transfers, fixed-term deposits, credit management with Hangfire recurring interest/reminder jobs, and real-time stock trading via the AlphaVantage API
