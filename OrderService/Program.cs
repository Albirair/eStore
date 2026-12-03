using eStore.Contracts;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

WebApplication app = builder.Build();
app.MapGet("/api/orders", static () => TypedResults.Ok(new ServiceStatusDto("orders", "ready")));
app.MapDefaultEndpoints();
app.Run();
