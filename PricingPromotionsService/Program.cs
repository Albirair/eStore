using eStore.Contracts;
using eStore.ServiceDefaults;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

WebApplication app = builder.Build();
app.MapGet("/api/pricing", static () => TypedResults.Ok(new ServiceStatusDto("pricing-promotions", "ready")));
app.MapDefaultEndpoints();
app.Run();
