using eStore.Contracts;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

WebApplication app = builder.Build();
app.MapGet("/api/cart", static () => TypedResults.Ok(new ServiceStatusDto("cart-checkout", "ready")));
app.MapGet("/api/checkout", static () => TypedResults.Ok(new ServiceStatusDto("cart-checkout", "ready")));
app.MapDefaultEndpoints();
app.Run();
