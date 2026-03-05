using Microsoft.OpenApi.Models;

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
}
app.UseHttpsRedirection();
RouteHandler.MapRoutes(app);

app.Run();