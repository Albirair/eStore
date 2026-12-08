using System.Text.Json.Serialization;
using eStore.OrderService.Data;
using eStore.OrderService.Endpoints;
using eStore.OrderService.Services;
using eStore.ServiceDefaults;
using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

string connectionString = builder.Configuration.GetConnectionString("orders")
    ?? throw new InvalidOperationException("Connection string 'orders' not found.");
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddHttpClient<ICatalogClient, CatalogClient>(client =>
    client.BaseAddress = new Uri("https+http://catalog-service/"));
builder.Services.AddScoped<IOrderService, OrderManagementService>();

WebApplication app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapOrderEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
    OrderDbContext dbContext = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    await dbContext.Database.MigrateAsync(app.Lifetime.ApplicationStopping);
}

app.MapDefaultEndpoints();
app.Run();
