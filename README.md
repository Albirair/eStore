# eStore

eStore is a .NET 10 / C# 14 ecommerce microservices starter solution. `eStore.slnx` contains an Aspire AppHost, shared service defaults, a Blazor storefront/API gateway, seven service projects, shared Protobuf contracts, and focused validation tests.

## Architecture

- **Storefront** is a Blazor Web App with ASP.NET Core Identity cookie authentication. Registration and sign-in use email addresses; new accounts must confirm email before they can sign in. The gateway uses YARP, Aspire service discovery, and configurable rate limiting.
- **Services** are separate ASP.NET Core projects: user, catalog, cart/checkout, payment, order, pricing/promotions, and analytics/monitoring. Catalog owns item and stock data, seeds its SQL tables from `CatalogService/catalog.json` when the item table is empty, and exposes the catalog at `/api/catalog`; the other service APIs remain status stubs intended as domain implementation boundaries.
- **AppHost** provisions SQL Server 2025 (`2025-CU9-GDR1-ubuntu-24.04`), Redis, Kafka, the MailCatcher SMTP/UI container (`sj26/mailcatcher:v0.11.0`), service-specific database connection resources, and Kafka event topics.
- **Contracts** contains versioned Protobuf integration event messages. **ServiceDefaults** enables service discovery, standard HTTP resilience, OpenTelemetry, and health endpoints.
- **Identity persistence** uses SQL Server EF Core migrations, a database uniqueness/check constraint for email, and a shared data-protection key ring. The gateway's order, cart, checkout, and payment routes require an authenticated cookie; the catalog route is public.

## Run locally

Prerequisites: .NET 10 SDK, Aspire CLI, and Docker Desktop/Engine.

```powershell
aspire run
```

In development, the Identity migration is applied at startup and confirmation messages are sent to MailCatcher. Open the Aspire dashboard for the storefront URL and the MailCatcher web UI (port `1080`; SMTP is on `1025`). Configure SMTP and gateway limits through `Email:*` and `Gateway:RateLimit:*` settings.

```powershell
dotnet test eStore.slnx
```

## Deployment

Each service is a separate project and receives its own named SQL database resource, suitable for independent image builds and Kubernetes Deployments. Keep service databases private to the cluster and expose the Storefront gateway as the ingress. Persist SQL Server and Redis data, configure production SMTP and HTTPS certificates through deployment secrets, and run EF Core migrations as a deployment step before scaling out the gateway. Aspire's production publish pipeline can generate deployment artifacts from `AppHost`.

The current code is an **architecture starter**, not a complete commerce implementation: aside from catalog listing and seeded catalog/stock persistence, the six remaining domain APIs expose health/status endpoints; catalog CRUD, cart/order workflows, payment-provider integrations, and other domain persistence remain to be implemented. Kafka topics and Protobuf contracts are provisioned, but transactional outbox/inbox processing, idempotency handling, and business event consumers/producers are not implemented yet. Do not treat the payment or order stubs as production-ready.

## License and attribution

The catalog seed data was copied from Microsoft's [eShop Reference Application](https://github.com/dotnet/eShop), the main source of inspiration for this application.

Licensed under the GNU Affero General Public License v3.0; see [LICENSE](./LICENSE). Author: Musab Albirair <musabalbirair@gmail.com>.
