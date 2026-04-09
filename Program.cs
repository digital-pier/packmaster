using Microsoft.EntityFrameworkCore;
using PackMaster.Data;
using PackMaster.Data.Seed;
using PackMaster.Endpoints;
using PackMaster.Services;
using Anthropic.SDK;
using dotenv.net;
using Swashbuckle.AspNetCore;


DotEnv.Load(new DotEnvOptions(ignoreExceptions: true));

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? builder.Configuration.GetConnectionString("DefaultConnection");

if (connectionString != null && (connectionString.StartsWith("postgres://") || connectionString.StartsWith("postgresql://")))
{
    connectionString = ConvertPostgresUrlToConnectionString(connectionString);
}

builder.Services.AddDbContext<AppDbContext>(opts => opts.UseNpgsql(connectionString));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ContainerLookupService>();
builder.Services.AddScoped<ItemIdentificationService>();
builder.Services.AddScoped<PackingAlgorithmService>();
builder.Services.AddScoped<PlanGenerationService>();
builder.Services.AddSingleton(sp => new AnthropicClient(
    Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY") ?? ""));

builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("DevCors");

// Auto-migrate and seed on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    if (!db.RentalTrucks.Any())
    {
        db.RentalTrucks.AddRange(RentalTruckSeed.GetTrucks());
        db.RentalTrucks.AddRange(PodsSeed.GetContainers());
        db.VehicleBeds.AddRange(VehicleBedSeed.GetBeds());
        db.CargoVehicles.AddRange(CargoVehicleSeed.GetVehicles());
        db.ItemCatalog.AddRange(ItemCatalogSeed.GetItems());
        await db.SaveChangesAsync();
    }
    else if (!db.RentalTrucks.Any(t => t.Company == "pods"))
    {
        db.RentalTrucks.AddRange(PodsSeed.GetContainers());
        await db.SaveChangesAsync();
    }
}



app.MapContainersEndpoints();
app.MapItemsEndpoints();
app.MapSessionsEndpoints();
app.MapPlansEndpoints();

app.MapGet("/health", () => Results.Ok(new { status = "ok", timestamp = DateTime.UtcNow }));

app.Run();

static string ConvertPostgresUrlToConnectionString(string url)
{
    var uri = new Uri(url);
    var userInfo = uri.UserInfo.Split(':');
    var host = uri.Host;
    var port = uri.Port > 0 ? uri.Port : 5432;
    var database = uri.AbsolutePath.TrimStart('/');
    var username = userInfo[0];
    var password = userInfo.Length > 1 ? userInfo[1] : "";

    return $"Host={host};Port={port};Database={database};Username={username};Password={password};SSL Mode=Require;Trust Server Certificate=true";
}
