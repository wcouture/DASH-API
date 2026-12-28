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
    public async Task<ActionResult<Game>> RegisterGameAsync([FromBody] RegisterGameRequest request)
    {
        var game = await _gameService.RegisterGameAsync(request.Title, request.Description, request.GameId);
        return Ok(game);
    }

    [HttpPost("start")]
    public async Task<ActionResult<GameRun>> StartGameAsync([FromBody] StartGameRequest request)
    {
        try
        {
            var gameRun = await _gameService.StartGameAsync(request.CoupleId, request.GameId);
            return Ok(gameRun);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{coupleId}/{gameId}")]
    public async Task<ActionResult<GameRun>> GetGameRunAsync(int coupleId, int gameId)
    {
        var gameRun = await _gameService.GetGameRunAsync(coupleId, gameId);
        if (gameRun == null)
        {
            return NotFound();
        }
        return Ok(gameRun);
    }

    [HttpGet("{coupleId}/{gameId}/state")]
    public async Task<ActionResult<string>> GetGameStateAsync(int coupleId, int gameId)
    {
        try
        {
            var state = await _gameService.GetGameStateAsync(coupleId, gameId);
            return Ok(state);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPut("{coupleId}/{gameId}/state")]
    public async Task<ActionResult> UpdateGameStateAsync(int coupleId, int gameId, [FromBody] UpdateGameStateRequest request)
    {
        try
        {
            await _gameService.UpdateGameStateAsync(coupleId, gameId, request.GameState);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{coupleId}/{gameId}")]
    public async Task<ActionResult> EndGameAsync(int coupleId, int gameId)
    {
        await _gameService.EndGameAsync(coupleId, gameId);
        return NoContent();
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
