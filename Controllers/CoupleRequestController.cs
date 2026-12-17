using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("request")]
public sealed class CoupleRequestController(
    ICoupleDataService coupleDataService) : ControllerBase
{
    [HttpGet("{userId:int}")]
    public Task<IResult> GetCoupleRequest(int userId)
    {
        return coupleDataService.GetCoupleRequest(userId);
    }

    [HttpPost("send")]
    public Task<IResult> SendCoupleRequest(int userIdFrom, int userIdTo)
    {
        return coupleDataService.SendCoupleRequest(userIdFrom, userIdTo);
    }
}
