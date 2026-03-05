public interface ICoupleDataService
{
    Task<IResult> GetCouple(int userId);
    Task<IResult> CreateCouple(int user1Id, int user2Id);
    Task<IResult> DeleteCouple(int coupleId);

    Task<IResult> GetUser(int userId);
    Task<IResult> CreateUser(string name);
    Task<IResult> UpdateUser(int userId, string name);
    Task<IResult> DeleteUser(int userId);
}