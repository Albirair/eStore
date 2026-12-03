using eStore.Contracts;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

WebApplication app = builder.Build();
app.MapGet("/api/inventory", static () => TypedResults.Ok(new ServiceStatusDto("inventory", "ready")));
app.MapDefaultEndpoints();
app.Run();
