public interface IGameService
{
    Task<Game> RegisterGameAsync(string title, string description, string gameId);
    Task<GameResponse?> FindGameAsync(string gameId, CancellationToken cancellationToken);
    Task<GameRun> StartGameAsync(int coupleId, int gameId);
    Task<GameRun?> GetGameRunAsync(int coupleId, int gameId);
    Task<string> GetGameStateAsync(int coupleId, int gameId);
    Task UpdateGameStateAsync(int coupleId, int gameId, string gameState, string? expectedGameState, CancellationToken cancellationToken);
    Task EndGameAsync(int coupleId, int gameId);
}
