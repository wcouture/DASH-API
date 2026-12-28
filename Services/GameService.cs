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

    public async Task<GameRun> StartGameAsync(int coupleId, int gameId)
    {
        var game = await _context.Games.FindAsync(gameId);
        if (game == null)
        {
            throw new KeyNotFoundException($"Game with id {gameId} not found");
        }

        var existingRun = await _context.GameRuns
            .FirstOrDefaultAsync(gr => gr.CoupleId == coupleId && gr.GameId == gameId && gr.IsActive);
        
        if (existingRun != null)
        {
            throw new InvalidOperationException($"An active game run already exists for couple {coupleId} and game {gameId}");
        }

        var gameRun = new GameRun
        {
            GameId = gameId,
            CoupleId = coupleId,
            IsActive = true,
            GameState = "{}"
        };
        _context.GameRuns.Add(gameRun);
        await _context.SaveChangesAsync();
        return gameRun;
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

    public async Task UpdateGameStateAsync(int coupleId, int gameId, string gameState)
    {
        var gameRun = await GetGameRunAsync(coupleId, gameId);
        if (gameRun == null)
        {
            throw new KeyNotFoundException($"No active game run found for couple {coupleId} and game {gameId}");
        }
        gameRun.GameState = gameState;
        _context.GameRuns.Update(gameRun);
        await _context.SaveChangesAsync();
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
}
