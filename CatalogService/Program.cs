using eStore.Contracts;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

WebApplication app = builder.Build();
app.MapGet("/api/catalog", static () => TypedResults.Ok(new ServiceStatusDto("catalog", "ready")));
app.MapDefaultEndpoints();
app.Run();
