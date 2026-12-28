using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("game")]
public class GameController : ControllerBase
{
    private readonly IGameService _gameService;

    public GameController(IGameService gameService)
    {
        _gameService = gameService;
    }

    [HttpPost("register")]
    public async Task RegisterGameAsync([FromBody] RegisterGameRequest request)
    {
        await _gameService.RegisterGameAsync(request.Title, request.Description, request.GameId);
    }

    [HttpPost("start")]
    public async Task<GameRun> StartGameAsync([FromBody] StartGameRequest request)
    {
        return await _gameService.StartGameAsync(request.CoupleId, request.GameId);
    }

    [HttpGet("{coupleId}/{gameId}")]
    public async Task<ActionResult<GameRun>> GetGameRunAsync(int coupleId, int gameId)
    {
        var gameRun = await _gameService.GetGameRunAsync(coupleId, gameId);
        if (gameRun == null)
        {
            return NotFound();
        }
        return gameRun;
    }

    [HttpGet("{coupleId}/{gameId}/state")]
    public async Task<ActionResult<string>> GetGameStateAsync(int coupleId, int gameId)
    {
        try
        {
            var state = await _gameService.GetGameStateAsync(coupleId, gameId);
            return Ok(state);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpPut("{coupleId}/{gameId}/state")]
    public async Task UpdateGameStateAsync(int coupleId, int gameId, [FromBody] UpdateGameStateRequest request)
    {
        await _gameService.UpdateGameStateAsync(coupleId, gameId, request.GameState);
    }

    [HttpDelete("{coupleId}/{gameId}")]
    public async Task EndGameAsync(int coupleId, int gameId)
    {
        await _gameService.EndGameAsync(coupleId, gameId);
    }
}

public class RegisterGameRequest
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string GameId { get; set; } = "";
}

public class StartGameRequest
{
    public int CoupleId { get; set; }
    public int GameId { get; set; }
}

public class UpdateGameStateRequest
{
    public string GameState { get; set; } = "";
}
