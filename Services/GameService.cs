using Microsoft.EntityFrameworkCore;

public class GameService : IGameService
{
    private readonly DASHDataContext _context;

    public GameService(DASHDataContext context)
    {
        _context = context;
    }

    public async Task<Game> RegisterGameAsync(string title, string description, string gameId)
    {
        var existingGame = await _context.Games
            .FirstOrDefaultAsync(g => g.GameIdentifier == gameId);

        if (existingGame != null)
        {
            return existingGame;
        }

        var game = new Game
        {
            Title = title,
            Description = description,
            GameIdentifier = gameId
        };
        _context.Games.Add(game);
        await _context.SaveChangesAsync();
        return game;
    }

    public Task<GameResponse?> FindGameAsync(string gameId, CancellationToken cancellationToken)
    {
        return _context.Games
            .Where(game => game.GameIdentifier == gameId)
            .Select(game => new GameResponse(game.GameId, game.Title, game.Description, game.GameIdentifier))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<GameRun> StartGameAsync(int coupleId, int gameId)
    {
        var game = await _context.Games.FindAsync(gameId);
        if (game == null)
        {
            throw new KeyNotFoundException($"Game with id {gameId} not found");
        }

        var inserted = await _context.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO "GameRuns" ("GameId", "CoupleId", "IsActive", "GameState")
            SELECT {gameId}, {coupleId}, 1, {"{}"}
            WHERE NOT EXISTS (
                SELECT 1 FROM "GameRuns"
                WHERE "CoupleId" = {coupleId} AND "GameId" = {gameId} AND "IsActive" = 1
            )
            """);

        if (inserted == 0)
        {
            throw new InvalidOperationException($"An active game run already exists for couple {coupleId} and game {gameId}");
        }

        return await _context.GameRuns.FirstAsync(gr => gr.CoupleId == coupleId && gr.GameId == gameId && gr.IsActive);
    }

    public async Task<GameRun?> GetGameRunAsync(int coupleId, int gameId)
    {
        return await _context.GameRuns
            .FirstOrDefaultAsync(gr => gr.CoupleId == coupleId && gr.GameId == gameId && gr.IsActive);
    }

    public async Task<string> GetGameStateAsync(int coupleId, int gameId)
    {
        var gameRun = await GetGameRunAsync(coupleId, gameId);
        if (gameRun == null)
        {
            throw new KeyNotFoundException($"No active game run found for couple {coupleId} and game {gameId}");
        }
        return gameRun.GameState;
    }

    public async Task UpdateGameStateAsync(int coupleId, int gameId, string gameState, string? expectedGameState, CancellationToken cancellationToken)
    {
        var activeRuns = _context.GameRuns.Where(gr => gr.CoupleId == coupleId && gr.GameId == gameId && gr.IsActive);
        var runId = await activeRuns.Select(gr => (int?)gr.GameRunId).FirstOrDefaultAsync(cancellationToken);
        if (runId is null)
        {
            throw new KeyNotFoundException($"No active game run found for couple {coupleId} and game {gameId}");
        }
        var activeRun = activeRuns.Where(gr => gr.GameRunId == runId);
        var matchingRuns = expectedGameState is null
            ? activeRun
            : activeRun.Where(gr => gr.GameState == expectedGameState);
        var updated = await matchingRuns.ExecuteUpdateAsync(
            setters => setters.SetProperty(gr => gr.GameState, gameState), cancellationToken);
        if (updated != 0) return;
        if (!await activeRun.AnyAsync(cancellationToken))
        {
            throw new KeyNotFoundException($"No active game run found for couple {coupleId} and game {gameId}");
        }
        throw new GameStateConflictException();
    }

    public async Task EndGameAsync(int coupleId, int gameId)
    {
        var gameRun = await GetGameRunAsync(coupleId, gameId);
        if (gameRun != null)
        {
            _context.GameRuns.Remove(gameRun);
            await _context.SaveChangesAsync();
        }
    }

    public sealed class GameStateConflictException : Exception;
}
