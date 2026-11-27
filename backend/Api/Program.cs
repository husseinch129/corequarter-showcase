using FitPlatform.API.Infrastructure;
using FitPlatform.Application.Providers;
using FitPlatform.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// The keeper keeps this process-local database alive between HTTP request scopes.
var database = new SqliteConnectionStringBuilder {
    DataSource = Guid.NewGuid().ToString(), Mode = SqliteOpenMode.Memory,
    Cache = SqliteCacheMode.Shared, Pooling = false, ForeignKeys = true
}.ToString();
await using var keeper = new SqliteConnection(database);
await keeper.OpenAsync();

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(database));
builder.Services.AddScoped<IReferenceDataRepository, ReferenceDataRepository>();
builder.Services.AddScoped<IReferenceDataService, ReferenceDataService>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddControllers();

var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await DemoData.InitializeAsync(context);
}

app.UseExceptionHandler();
app.MapControllers();
await app.RunAsync();
