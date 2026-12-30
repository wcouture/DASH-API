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

    /// <summary>Finds a registered game by its identifier.</summary>
    [HttpGet("find/{gameId}")]
    [ProducesResponseType(typeof(GameResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GameResponse>> FindGameAsync(string gameId, CancellationToken cancellationToken)
    {
        var game = await _gameService.FindGameAsync(gameId, cancellationToken);
        return game is null ? NotFound() : Ok(game);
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
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> UpdateGameStateAsync(int coupleId, int gameId, [FromBody] UpdateGameStateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _gameService.UpdateGameStateAsync(coupleId, gameId, request.GameState, request.ExpectedGameState, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (GameService.GameStateConflictException)
        {
            return Conflict("The game state changed since it was read.");
        }
    }

    [HttpDelete("{coupleId}/{gameId}")]
    public async Task<ActionResult> EndGameAsync(int coupleId, int gameId)
    {
        await _gameService.EndGameAsync(coupleId, gameId);
        return NoContent();
    }
}

/// <summary>Represents a registered game.</summary>
public sealed record GameResponse(int GameId, string Title, string Description, string GameIdentifier);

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
    public string? ExpectedGameState { get; set; }
}
