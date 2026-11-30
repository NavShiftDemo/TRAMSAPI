using Microsoft.EntityFrameworkCore;
using TRAMSAPI.Web.Conventions;
using TRAMSAPI.Infrastructure;
using TRAMSAPI.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(options =>
{
    options.Conventions.Add(new VehicleMasterApiResponseConvention());
});
// builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "TRAMSAPI - Vehicle Master", Version = "v1" });
});

// Infrastructure + Application Services Dependency Injection
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TRAMSAPI Vehicle Master v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Health check endpoint to verify database connectivity and seed data
app.MapGet("/api/health", async (ApplicationDbContext db) =>
{
    var canConnect = await db.Database.CanConnectAsync();
    var tableCount = await db.TablesList.CountAsync();
    var adminUser = await db.Users.Select(u => new { u.UserId, u.Name, u.Email, u.IsActive }).FirstOrDefaultAsync();

    return Results.Ok(new
    {
        status = "Healthy",
        databaseConnected = canConnect,
        totalTablesSeeded = tableCount,
        seededAdminUser = adminUser
    });
})
.WithName("HealthCheck")
.WithOpenApi();

app.Run();

