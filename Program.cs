using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSystemd();

var sqliteBuilder = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=dash.db");

if (!Path.IsPathRooted(sqliteBuilder.DataSource))
{
    sqliteBuilder.DataSource = Path.Combine(builder.Environment.ContentRootPath, sqliteBuilder.DataSource);
}

var connectionString = sqliteBuilder.ToString();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddScoped<ICoupleDataService, CoupleService>();
builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.AddScoped<IGameService, GameService>();
builder.Services.AddDbContext<DASHDataContext>(options => options.UseSqlite(connectionString));
builder.Services.AddHostedService<DailyQuestionWorker>();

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

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DASHDataContext>();
    db.Database.Migrate();
/*
    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS "Users" (
            "UserId" INTEGER NOT NULL CONSTRAINT "PK_Users" PRIMARY KEY AUTOINCREMENT,
            "Name" TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS "Couples" (
            "CoupleId" INTEGER NOT NULL CONSTRAINT "PK_Couples" PRIMARY KEY AUTOINCREMENT,
            "User1Id" INTEGER NOT NULL,
            "User2Id" INTEGER NOT NULL
        );
        CREATE TABLE IF NOT EXISTS "Questions" (
            "QuestionId" INTEGER NOT NULL CONSTRAINT "PK_Questions" PRIMARY KEY AUTOINCREMENT,
            "Date" TEXT NOT NULL,
            "Text" TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS "Answers" (
            "AnswerId" INTEGER NOT NULL CONSTRAINT "PK_Answers" PRIMARY KEY AUTOINCREMENT,
            "QuestionId" INTEGER NOT NULL,
            "UserId" INTEGER NOT NULL,
            "Text" TEXT NOT NULL
        );
        """);

    Console.WriteLine($"SQLite database: {sqliteBuilder.DataSource}");
    */
}

app.Run();