using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using TaxCalculate.Data;
using TaxCalculate.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure Data Protection key storage inside App_Data
var keysFolder = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "dp_keys");
if (!Directory.Exists(keysFolder))
{
    Directory.CreateDirectory(keysFolder);
}
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysFolder))
    .SetApplicationName("CambodiaTaxCalculator");

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

// Database registration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=(localdb)\\mssqllocaldb;Database=CambodiaTaxDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(connectionString, sqlServerOptions =>
    {
        sqlServerOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(2),
            errorNumbersToAdd: null);
    });
});

// Register application services
builder.Services.AddSingleton<ITaxCalculationService>(sp => new TaxCalculationService(sp.GetService<IConfiguration>()));
builder.Services.AddScoped<ICalculationHistoryService, CalculationHistoryService>();

// Self-test progressive tax calculation logic on startup
try
{
    TaxCalculate.Tests.TaxCalculationServiceTests.RunAllTests();
}
catch (Exception ex)
{
    Console.WriteLine($"Test verification: {ex.Message}");
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
