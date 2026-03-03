public class RouteHandler : IRouteHandler
{
    ICoupleDataService _coupleDataService;
    public RouteHandler()
    {
        _coupleDataService = new TestingCoupleService();
    }

    public void MapRoutes(WebApplication app)
    {
        app.MapGet("/couple/{id}", (int id) => _coupleDataService.GetCouple(id));
        app.MapGet("/user/{id}", (int id) => _coupleDataService.GetUser(id));

        app.MapPost("/couple", (int id1, int id2) => _coupleDataService.CreateCouple(id1, id2));
        app.MapPost("/user", (string name) => _coupleDataService.CreateUser(name));

        app.MapDelete("/couple", (int id) => _coupleDataService.DeleteCouple(id));
        app.MapDelete("/user", (int id) => _coupleDataService.DeleteUser(id));

        app.MapPut("/user", (int id, string name) => _coupleDataService.UpdateUser(id, name));
    }
}