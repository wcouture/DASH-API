public class RouteHandler
{
    public static void MapRoutes(WebApplication app)
    {
        // Testing routes, comment out on production
        app.MapGet("/couples", async (ICoupleDataService _coupleDataService) => await _coupleDataService.AllCouples());
        app.MapGet("/users", async (ICoupleDataService _coupleDataService) => await _coupleDataService.AllUsers());
        // =========================================

        app.MapGet("/couple/{id}", async (int id, ICoupleDataService _coupleDataService) => await _coupleDataService.GetCouple(id));
        app.MapGet("/user/{id}", async (int id, ICoupleDataService _coupleDataService) => await _coupleDataService.GetUser(id));

        app.MapPost("/couple", async (Couple couple, ICoupleDataService _coupleDataService) => await _coupleDataService.CreateCouple(couple.User1Id, couple.User2Id));
        app.MapPost("/user", async (User user, ICoupleDataService _coupleDataService) => await _coupleDataService.CreateUser(user.Name));

        app.MapDelete("/couple/{id}", async (int id, ICoupleDataService _coupleDataService) => await _coupleDataService.DeleteCouple(id));
        app.MapDelete("/user/{id}", async (int id, ICoupleDataService _coupleDataService) => await _coupleDataService.DeleteUser(id));

        app.MapPut("/user/{id}", async (int id, User user, ICoupleDataService _coupleDataService) => await _coupleDataService.UpdateUser(id, user.Name));
    }
}