public interface ICoupleDataService
{
    Task<Couple?> GetCouple(int userId);
    Task<Couple?> CreateCouple(int user1Id, int user2Id);
    Task<bool> DeleteCouple(int coupleId);

    Task<User?> GetUser(int userId);
    Task<User?> CreateUser(string name);
    Task<User?> UpdateUser(int userId, string name);
    Task<bool> DeleteUser(int userId);
}