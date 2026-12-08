using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using System.Security.Claims;
using eStore.Storefront;
using eStore.Storefront.Components;
using eStore.Storefront.Components.Account;
using eStore.Storefront.Data;
using eStore.Storefront.Email;
using eStore.Storefront.Services;
using Yarp.ReverseProxy.Transforms;
using eStore.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

string connectionString = builder.Configuration.GetConnectionString("identity")
    ?? throw new InvalidOperationException("Connection string 'identity' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
DataProtectionKeyRingOptions keyRingOptions = builder.Configuration
    .GetSection(DataProtectionKeyRingOptions.SectionName)
    .Get<DataProtectionKeyRingOptions>() ?? new DataProtectionKeyRingOptions();
builder.Services.AddOptions<DataProtectionKeyRingOptions>()
    .Bind(builder.Configuration.GetSection(DataProtectionKeyRingOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddDataProtection()
    .SetApplicationName("eStore")
    .PersistKeysToFileSystem(new DirectoryInfo(keyRingOptions.KeyRingPath));

string redisConnectionString = builder.Configuration.GetConnectionString("cache")
    ?? throw new InvalidOperationException("Connection string 'cache' not found.");
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = redisConnectionString;
    options.InstanceName = "eStore:";
});

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddOptions<EmailOptions>()
    .Bind(builder.Configuration.GetSection(EmailOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddTransient<IEmailSender<ApplicationUser>, SmtpIdentityEmailSender>();
builder.Services.AddHttpClient<ICatalogStoreClient, CatalogStoreClient>(client =>
    client.BaseAddress = new Uri("https+http://catalog-service/"));
builder.Services.AddHttpClient<ICartStoreClient, CartStoreClient>(client =>
    client.BaseAddress = new Uri("https+http://cart-checkout-service/"));
builder.Services.AddHttpClient<IOrderStoreClient, OrderStoreClient>(client =>
    client.BaseAddress = new Uri("https+http://order-service/"));
builder.Services.AddOptions<GatewayRateLimitOptions>()
    .Bind(builder.Configuration.GetSection(GatewayRateLimitOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
var rateLimitOptions = builder.Configuration
    .GetSection(GatewayRateLimitOptions.SectionName)
    .Get<GatewayRateLimitOptions>() ?? new GatewayRateLimitOptions();
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("gateway", limiter =>
    {
        limiter.PermitLimit = rateLimitOptions.PermitLimit;
        limiter.Window = TimeSpan.FromSeconds(rateLimitOptions.WindowSeconds);
        limiter.QueueLimit = rateLimitOptions.QueueLimit;
        limiter.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });
});
builder.Services.AddAuthorization(options =>
    options.AddPolicy("authenticated", policy => policy.RequireAuthenticatedUser()));
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddServiceDiscoveryDestinationResolver()
    .AddTransforms(transformBuilder =>
    {
        if (transformBuilder.Route.RouteId is not ("order-api" or "cart-api" or "checkout-api"))
        {
            return;
        }

        transformBuilder.AddRequestTransform(transformContext =>
        {
            const string userIdHeader = "X-Authenticated-User";
            transformContext.ProxyRequest.Headers.Remove(userIdHeader);
            string? userId = transformContext.HttpContext.User
                .FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrWhiteSpace(userId))
            {
                transformContext.ProxyRequest.Headers.TryAddWithoutValidation(userIdHeader, userId);
            }

            return ValueTask.CompletedTask;
        });
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
    ApplicationDbContext dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync(app.Lifetime.ApplicationStopping);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();
app.MapReverseProxy().RequireRateLimiting("gateway");

app.Run();
