using eStore.Contracts;
using eStore.ServiceDefaults;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

WebApplication app = builder.Build();
app.MapGet("/api/users", static () => TypedResults.Ok(new ServiceStatusDto("users", "ready")));
app.MapDefaultEndpoints();
app.Run();
