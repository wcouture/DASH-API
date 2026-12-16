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

    [HttpGet("/couples")]
    public Task<IResult> GetAll()
    {
        return coupleDataService.AllCouples();
    }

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
