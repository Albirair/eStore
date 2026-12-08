using Microsoft.Extensions.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sqlserver", port: 2071)
    .WithImageTag("2025-CU9-GDR1-ubuntu-24.04")
    .WithDataVolume("eStore-SQL-Server")
    .WithLifetime(ContainerLifetime.Persistent);
var identityDb = sqlServer.AddDatabase("identity", "Identity");
var userDb = sqlServer.AddDatabase("users", "Users");
var catalogDb = sqlServer.AddDatabase("catalog", "Catalog");
var cartDb = sqlServer.AddDatabase("cart", "CartCheckout");
var paymentDb = sqlServer.AddDatabase("payment", "Payments");
var orderDb = sqlServer.AddDatabase("orders", "Orders");
var pricingDb = sqlServer.AddDatabase("pricing", "Pricing");
var analyticsDb = sqlServer.AddDatabase("analytics", "Analytics");

var cache = builder.AddRedis("cache");
var kafka = builder.AddKafka("kafka", 6120)
    .WithDataVolume("eStore-Kafka")
    .WithLifetime(ContainerLifetime.Persistent);
var kafkaTopics = builder.AddContainer("kafka-topic-setup", "confluentinc/confluent-local", "8.4.0")
    .WithEntrypoint("bash")
    .WithArgs("-c", "until kafka-topics --bootstrap-server kafka:9092 --list >/dev/null 2>&1; do sleep 2; done; for topic in user-events catalog-events cart-events payment-events order-events pricing-events analytics-events; do kafka-topics --bootstrap-server kafka:9092 --create --if-not-exists --topic \"$topic\" || exit 1; done; tail -f /dev/null")
    .WithReference(kafka)
    .WaitFor(kafka);

if (builder.Environment.IsDevelopment())
{
    builder.AddContainer("mailcatcher", "sj26/mailcatcher", "v0.11.0")
        .WithHttpEndpoint(port: 1080, targetPort: 1080, name: "web")
        .WithEndpoint(port: 1025, targetPort: 1025, name: "smtp");
}

var userService = builder.AddDotnetProject("user-service", "..\\UserService\\UserService.csproj")
    .WithReference(userDb).WaitFor(userDb).WithReference(cache).WithReference(kafka).WaitFor(kafkaTopics);
var catalogService = builder.AddDotnetProject("catalog-service", "..\\CatalogService\\CatalogService.csproj")
    .WithReference(catalogDb).WaitFor(catalogDb).WithReference(cache).WithReference(kafka).WaitFor(kafkaTopics);
var orderService = builder.AddDotnetProject("order-service", "..\\OrderService\\OrderService.csproj")
    .WithReference(orderDb).WaitFor(orderDb).WithReference(cache).WithReference(kafka).WaitFor(kafkaTopics)
    .WithReference(catalogService).WaitFor(catalogService);
var cartCheckoutService = builder.AddDotnetProject("cart-checkout-service", "..\\CartCheckoutService\\CartCheckoutService.csproj")
    .WithReference(cartDb).WaitFor(cartDb).WithReference(cache).WithReference(kafka).WaitFor(kafkaTopics)
    .WithReference(catalogService).WaitFor(catalogService)
    .WithReference(orderService).WaitFor(orderService);
var paymentService = builder.AddDotnetProject("payment-service", "..\\PaymentService\\PaymentService.csproj")
    .WithReference(paymentDb).WaitFor(paymentDb).WithReference(cache).WithReference(kafka).WaitFor(kafkaTopics);
var pricingService = builder.AddDotnetProject("pricing-promotions-service", "..\\PricingPromotionsService\\PricingPromotionsService.csproj")
    .WithReference(pricingDb).WaitFor(pricingDb).WithReference(cache).WithReference(kafka).WaitFor(kafkaTopics);
var analyticsService = builder.AddDotnetProject("analytics-monitoring-service", "..\\AnalyticsMonitoringService\\AnalyticsMonitoringService.csproj")
    .WithReference(analyticsDb).WaitFor(analyticsDb).WithReference(cache).WithReference(kafka).WaitFor(kafkaTopics);

var storefront = builder.AddDotnetProject("storefront", "..\\Storefront\\Storefront.csproj")
    .WithReference(identityDb)
    .WaitFor(identityDb)
    .WithReference(cache)
    .WaitFor(cache)
    .WithReference(userService)
    .WithReference(catalogService)
    .WithReference(cartCheckoutService)
    .WithReference(paymentService)
    .WithReference(orderService);

if (builder.Environment.IsDevelopment())
{
    storefront
        .WithEnvironment("Email__SmtpHost", "localhost")
        .WithEnvironment("Email__SmtpPort", "1025")
        .WithEnvironment("Email__From", "no-reply@estore.local");
}

builder.Build().Run();
