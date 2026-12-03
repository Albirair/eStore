using eStore.Contracts;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

WebApplication app = builder.Build();
app.MapGet("/api/analytics", static () => TypedResults.Ok(new ServiceStatusDto("analytics-monitoring", "ready")));
app.MapDefaultEndpoints();
app.Run();
