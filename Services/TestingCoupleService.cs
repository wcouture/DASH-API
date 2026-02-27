public class TestingCoupleService : ICoupleDataService {
    int _nextUserId = 1;
    int _nextCoupleId = 1;

    List<Couple> _couples;
    List<User> _users;
    
    public TestingCoupleService() {
        _couples = new List<Couple>();
        _users = new List<User>();
    }

    // Couple methods
    public Task<Couple?> GetCouple(int userId) {
        Couple? couple = _couples.FirstOrDefault(c => c.User1Id == userId || c.User2Id == userId);
        return Task.FromResult<Couple?>(couple);
    }
    public Task<Couple?> CreateCouple(int user1Id, int user2Id){
        Couple newCouple = new Couple { CoupleId = _nextCoupleId++, User1Id = user1Id, User2Id = user2Id };
        _couples.Add(newCouple);
        return Task.FromResult<Couple?>(newCouple);
    }
    public Task<bool> DeleteCouple(int coupleId) {
        Couple? couple = _couples.FirstOrDefault(c => c.CoupleId == coupleId);
        if (couple != null) {
            _couples.Remove(couple);
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }

    // User methods
    public Task<User?> GetUser(int userId) {
        User? user = _users.FirstOrDefault(u => u.UserId == userId);
        return Task.FromResult<User?>(user);
    }
    public Task<User?> CreateUser(string name) {
        User newUser = new User { Name = name, UserId = _nextUserId++ };
        _users.Add(newUser);
        return Task.FromResult<User?>(newUser);
    }
    public Task<User?> UpdateUser(int userId, string name) {
        User? user = _users.FirstOrDefault(u => u.UserId == userId);
        if (user != null) {
            user.Name = name;
            return Task.FromResult<User?>(user);
        }
        return Task.FromResult<User?>(null);
    }
    public Task<bool> DeleteUser(int userId) {
        User? user = _users.FirstOrDefault(u => u.UserId == userId);
        if (user != null) {
            _users.Remove(user);
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }
}