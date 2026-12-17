using Microsoft.EntityFrameworkCore;
using Prometheus;
using TaskApi.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
// Add services to the container.
builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(options =>
{
    options.IncludeScopes = true;
    options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
    options.UseUtcTimestamp = true;
});
var app = builder.Build();
// Configure the HTTP request pipeline.
app.UseHttpMetrics();
app.MapMetrics();
app.MapHealthChecks("/health");
app.MapGet("/config-check", (IConfiguration config, IHostEnvironment env) => new
{
    Environment = env.EnvironmentName,
    ConnectionString = config.GetConnectionString("Default"),
    ProcessUser = Environment.UserName
});

app.MapGet("/tasks", async (AppDbContext db) =>
    await db.Tasks.OrderBy(t => t.Id).ToListAsync());

app.MapPost("/tasks", async (TaskItem input, AppDbContext db) =>
{
    var item = new TaskItem { Title = input.Title, IsDone = input.IsDone };
    db.Tasks.Add(item);
    await db.SaveChangesAsync();
    return Results.Created($"/tasks/{item.Id}", item);
});
app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
