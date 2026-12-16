using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=dash.db";

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddScoped<ICoupleDataService, TestingCoupleService>();
builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.AddDbContext<DASHDataContext>(options => options.UseSqlite(connectionString));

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
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "DASH API v1");
});
app.UseHttpsRedirection();
app.MapControllers();

// Apply migrations and create database if it doesn't exist
using (var scope = app.Services.CreateScope())
{
    bool databaseInitialized = false;
    int attemptCount = 0;
    while (!databaseInitialized)
    {
        try
        {
            var db = scope.ServiceProvider.GetRequiredService<DASHDataContext>();
            db.Database.EnsureCreated();
            
            databaseInitialized = true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while initializing the database: {ex.Message}");
            Console.WriteLine("Retrying database initialization in 1 second...");
            attemptCount++;
            if (attemptCount >= 5)
            {
                // Environment.Exit(1);
                // return;
                break;
            }
            // Optionally, add a delay before retrying
            Thread.Sleep(1000);
        }
    }

}

app.Run();