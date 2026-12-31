using System.ComponentModel.DataAnnotations;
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

    /// <summary>Identifies the two users forming a couple.</summary>
    public sealed record CreateCoupleRequest(int User1Id, int User2Id);

    /// <summary>Sets the shared calendar date a couple started dating, or clears it with null.</summary>
    public sealed record UpdateCoupleAnniversaryRequest
    {
        [Range(1, int.MaxValue)]
        public required int UserId { get; init; }
        public required DateOnly? AnniversaryDate { get; init; }
    }

    /// <summary>The saved relationship start date, without a time or offset.</summary>
    public sealed record CoupleAnniversaryResponse(DateOnly? AnniversaryDate);

    /// <summary>Updates the shared anniversary date for a member of the specified couple.</summary>
    [HttpPatch("{coupleId:int}/anniversary")]
    [ProducesResponseType(typeof(CoupleAnniversaryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CoupleAnniversaryResponse>> UpdateAnniversary(
        int coupleId, UpdateCoupleAnniversaryRequest request, CancellationToken cancellationToken)
    {
        // A date may already be today in UTC+14, even if it is tomorrow in UTC.
        var latestDate = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(14));
        if (request.AnniversaryDate > latestDate)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, detail: "Choose today or a valid date in the past.");
        }

        var updated = await coupleDataService.UpdateAnniversary(
            coupleId, request.UserId, request.AnniversaryDate, cancellationToken);
        if (!updated)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, detail: "Couple not found for this user.");
        }
        return Ok(new CoupleAnniversaryResponse(request.AnniversaryDate));
    }

    [HttpPost]
    public Task<IResult> Create(CreateCoupleRequest couple, CancellationToken cancellationToken)
    {
        return coupleDataService.CreateCouple(couple.User1Id, couple.User2Id, cancellationToken);
    }

    [HttpDelete("{id:int}")]
    public Task<IResult> Delete(int id)
    {
        return coupleDataService.DeleteCouple(id);
    }
}
