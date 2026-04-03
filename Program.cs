using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=dash.db";

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped<ICoupleDataService, TestingCoupleService>();
builder.Services.AddSqlite<DASHDataContext>(connectionString);

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "DASH API",
        Description = "API for DASH application",
        Version = "v1"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "DASH API v1");
    });

    // Testing routes, comment out on production
    app.MapGet("/couples", async (ICoupleDataService _coupleDataService) => await _coupleDataService.AllCouples());
    app.MapGet("/users", async (ICoupleDataService _coupleDataService) => await _coupleDataService.AllUsers());
    // =========================================
}
app.UseHttpsRedirection();
RouteHandler.MapRoutes(app);
// Ensure the SQLite database is created and migrations are applied before the app starts.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var db = services.GetRequiredService<DASHDataContext>();
        db.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred migrating or initializing the database.");
        throw;
    }
}

app.Run();