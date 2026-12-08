using eStore.Contracts;
using eStore.ServiceDefaults;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

WebApplication app = builder.Build();
app.MapGet("/api/payments", static () => TypedResults.Ok(new ServiceStatusDto("payments", "ready")));
app.MapDefaultEndpoints();
app.Run();
