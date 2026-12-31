public interface ICoupleDataService
{
    // Testing operations, comment out on production
    Task<IResult> AllCouples();
    Task<IResult> AllUsers();
    // =============================================

    Task<IResult> GetCouple(int userId);
    Task<int?> FindCoupleId(int userId, CancellationToken cancellationToken);
    Task<IResult> CreateCouple(int user1Id, int user2Id, CancellationToken cancellationToken);
    Task<bool> UpdateAnniversary(int coupleId, int userId, DateOnly? anniversaryDate, CancellationToken cancellationToken);
    Task<IResult> DeleteCouple(int coupleId);

    Task<IResult> GetUser(int userId);
    Task<IResult> CreateUser(string name);
    Task<IResult> UpdateUser(int userId, string name);
    Task<IResult> DeleteUser(int userId);

    // Couple Request methods
    Task<IResult> GetCoupleRequest(int userId);
    Task<IResult> SendCoupleRequest(int userIdFrom, int userIdTo);
    Task<IResult> DeleteCoupleRequestsByUsers(int user1Id, int user2Id, CancellationToken cancellationToken = default);
}