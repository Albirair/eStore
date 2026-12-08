using eStore.CatalogService.Data;
using eStore.CatalogService.Data.Seeding;
using eStore.CatalogService.Models;
using eStore.CatalogService.Services;
using eStore.ServiceDefaults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
string connectionString = builder.Configuration.GetConnectionString("catalog")
    ?? throw new InvalidOperationException("Connection string 'catalog' not found.");
builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddScoped<ICatalogService, CatalogQueryService>();
WebApplication app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(app.Environment.ContentRootPath, "Pics")),
    RequestPath = "/api/catalog/images"
});
app.MapGet("/api/catalog", async (
    ICatalogService catalogService,
    CancellationToken cancellationToken) =>
    TypedResults.Ok(await catalogService.GetItemsAsync(cancellationToken)))
    .WithName("GetCatalogItems")
    .WithSummary("Get catalog items")
    .WithDescription("Returns catalog details and current stock information for every item.")
    .Produces<CatalogItemResponse[]>(StatusCodes.Status200OK);
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
    CatalogDbContext dbContext = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
    await dbContext.Database.MigrateAsync(app.Lifetime.ApplicationStopping);
    await CatalogSeeder.SeedIfEmptyAsync(
        dbContext,
        app.Environment.ContentRootPath,
        app.Lifetime.ApplicationStopping);
}
app.MapDefaultEndpoints();
app.Run();