using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

public sealed class DailyQuestionWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<DailyQuestionWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var catalogPath = Path.Combine(AppContext.BaseDirectory, "Data", "couples-questions.json");
        Dictionary<string, string[]>? categories;
        using (var stream = File.OpenRead(catalogPath))
        {
            categories = await JsonSerializer.DeserializeAsync<Dictionary<string, string[]>>(
                stream, cancellationToken: stoppingToken);
        }

        if (categories is null || categories.Count == 0 ||
            categories.Values.Any(category => category is null || category.Length == 0))
        {
            throw new InvalidDataException($"Question catalog '{catalogPath}' must contain nonempty categories.");
        }

        var prompts = categories.Values.SelectMany(category => category).ToArray();
        if (prompts.Any(string.IsNullOrWhiteSpace) ||
            prompts.Distinct(StringComparer.OrdinalIgnoreCase).Count() != prompts.Length)
        {
            throw new InvalidDataException($"Question catalog '{catalogPath}' contains blank or duplicate prompts.");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);
            try
            {
                await AddQuestionAsync(prompts, today, tomorrow, stoppingToken);
            }
            catch (Exception ex) when (ex is SqliteException or DbUpdateException)
            {
                logger.LogError(ex, "Could not add the daily question. Retrying in one minute.");
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                continue;
            }

            var delay = tomorrow - DateTime.UtcNow;
            if (delay > TimeSpan.Zero)
            {
                await Task.Delay(delay, stoppingToken);
            }
        }
    }

    private async Task AddQuestionAsync(
        string[] prompts, DateTime today, DateTime tomorrow, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DASHDataContext>();

        // SQLite's default write transaction keeps the daily check and insert together.
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        if (await db.Questions.AnyAsync(question => question.Date >= today && question.Date < tomorrow, cancellationToken))
        {
            return;
        }

        var usedPrompts = await db.Questions
            .Where(question => prompts.Contains(question.Text))
            .Select(question => question.Text)
            .Distinct()
            .ToListAsync(cancellationToken);
        var available = prompts.Except(usedPrompts, StringComparer.Ordinal).ToArray();
        if (available.Length == 0)
        {
            logger.LogWarning("No unused daily questions remain in the catalog.");
            return;
        }

        var now = DateTime.UtcNow;
        if (now >= tomorrow || now < today)
        {
            return;
        }

        var question = new Question
        {
            Date = now,
            Text = available[Random.Shared.Next(available.Length)]
        };
        db.Questions.Add(question);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        logger.LogInformation("Added daily question {QuestionId}.", question.QuestionId);
    }
}
