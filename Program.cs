using Microsoft.EntityFrameworkCore;
using PackMaster.Data;
using PackMaster.Data.Seed;
using PackMaster.Endpoints;
using PackMaster.Services;
using Anthropic.SDK;
using dotenv.net;
using Swashbuckle.AspNetCore;


DotEnv.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opts =>
    opts.UseNpgsql(Environment.GetEnvironmentVariable("DATABASE_URL") ?? builder.Configuration.GetConnectionString("DefaultConnection")));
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
