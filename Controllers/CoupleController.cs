using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("couple")]
public sealed class CoupleController(
    ICoupleDataService coupleDataService) : ControllerBase
{
    [HttpGet("{id:int}")]
    public Task<IResult> Get(int id)
    {
        return coupleDataService.GetCouple(id);
    }

    /// <summary>Finds the ID of the couple containing the specified user.</summary>
    [HttpGet("find/{userId:int}")]
    [ProducesResponseType(typeof(CoupleIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CoupleIdResponse>> Find(int userId, CancellationToken cancellationToken)
    {
        var coupleId = await coupleDataService.FindCoupleId(userId, cancellationToken);
        return coupleId.HasValue ? Ok(new CoupleIdResponse(coupleId.Value)) : NotFound();
    }

    [HttpGet("/couples")]
    public Task<IResult> GetAll()
    {
        return coupleDataService.AllCouples();
    }

    /// <summary>Identifies a couple containing the requested user.</summary>
    public sealed record CoupleIdResponse(int CoupleId);

    [HttpPost]
    public Task<IResult> Create(Couple couple)
    {
        return coupleDataService.CreateCouple(couple.User1Id, couple.User2Id);
    }

    [HttpDelete("{id:int}")]
    public Task<IResult> Delete(int id)
    {
        return coupleDataService.DeleteCouple(id);
    }
}
