using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("user")]
public sealed class UserController(
    ICoupleDataService coupleDataService) : ControllerBase
{
    [HttpGet("{id:int}")]
    public Task<IResult> Get(int id)
    {
        return coupleDataService.GetUser(id);
    }

    [HttpGet("/users")]
    public Task<IResult> GetAll()
    {
        return coupleDataService.AllUsers();
    }

    [HttpPost]
    public Task<IResult> Create(User user)
    {
        return coupleDataService.CreateUser(user.Name);
    }

    [HttpPut("{id:int}")]
    public Task<IResult> Update(int id, User user)
    {
        return coupleDataService.UpdateUser(id, user.Name);
    }

    [HttpDelete("{id:int}")]
    public Task<IResult> Delete(int id)
    {
        return coupleDataService.DeleteUser(id);
    }
}
