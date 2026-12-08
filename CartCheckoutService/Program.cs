using System.Text.Json.Serialization;
using eStore.CartCheckoutService.Data;
using eStore.CartCheckoutService.Endpoints;
using eStore.CartCheckoutService.Services;
using eStore.ServiceDefaults;
using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

string connectionString = builder.Configuration.GetConnectionString("cart")
    ?? throw new InvalidOperationException("Connection string 'cart' not found.");
builder.Services.AddDbContext<CartDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddHttpClient<ICatalogClient, CatalogClient>(client =>
    client.BaseAddress = new Uri("https+http://catalog-service/"));
builder.Services.AddHttpClient<IOrderClient, OrderClient>(client =>
    client.BaseAddress = new Uri("https+http://order-service/"));
builder.Services.AddScoped<ICartService, CartManagementService>();
builder.Services.AddScoped<ICheckoutService, CheckoutService>();

WebApplication app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapCartEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
    CartDbContext dbContext = scope.ServiceProvider.GetRequiredService<CartDbContext>();
    await dbContext.Database.MigrateAsync(app.Lifetime.ApplicationStopping);
}

app.MapDefaultEndpoints();
app.Run();
