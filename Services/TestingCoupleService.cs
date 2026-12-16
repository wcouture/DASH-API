using System.Net.NetworkInformation;
using Microsoft.EntityFrameworkCore;

public class TestingCoupleService : ICoupleDataService {
    private readonly DASHDataContext _context;
    
    public TestingCoupleService(DASHDataContext context) {
        _context = context;
    }

    public async Task<IResult> AllCouples() {
        var couples = await _context.Couples.ToListAsync();
        return Results.Ok(couples);
    }

    public async Task<IResult> AllUsers() {
        var users = await _context.Users.ToListAsync();
        return Results.Ok(users);
    }

    // Couple methods
    public async Task<IResult> GetCouple(int userId) {
        Couple? couple = await _context.Couples.FirstOrDefaultAsync(c => c.User1Id == userId || c.User2Id == userId);
        if (couple != null) {
            return Results.Ok(couple);
        }
        return Results.NotFound();
    }
    public async Task<IResult> CreateCouple(int user1Id, int user2Id){
        User? user1 = await _context.Users.FirstOrDefaultAsync(u => u.UserId == user1Id);
        if (user1 == null) {
            return Results.BadRequest($"User with ID {user1Id} does not exist.");
        }
        User? user2 = await _context.Users.FirstOrDefaultAsync(u => u.UserId == user2Id);
        if (user2 == null) {
            return Results.BadRequest($"User with ID {user2Id} does not exist.");
        }

        Couple? duplicateCouple = await _context.Couples.FirstOrDefaultAsync(c => c.User1Id == user1Id && c.User2Id == user2Id);
        if (duplicateCouple != null) {
            return Results.BadRequest("Couple already exists.");
        }

        Couple? inverseCouple = await _context.Couples.FirstOrDefaultAsync(c => c.User1Id == user2Id && c.User2Id == user1Id);
        if (inverseCouple != null) {
            return Results.BadRequest("Couple already exists.");
        }

        Couple? notSingle = await _context.Couples.FirstOrDefaultAsync(c => c.User1Id == user1Id || c.User2Id == user1Id || c.User1Id == user2Id || c.User2Id == user2Id);
        if (notSingle != null) {
            return Results.BadRequest("One of the users is already in a couple.");
        }

        Couple newCouple = new Couple { User1Id = user1Id, User2Id = user2Id };
        _context.Couples.Add(newCouple);
        await _context.SaveChangesAsync();
        return Results.Ok(newCouple);
    }
    public async Task<IResult> DeleteCouple(int coupleId) {
        Couple? couple = await _context.Couples.FirstOrDefaultAsync(c => c.CoupleId == coupleId);
        if (couple != null) {
            _context.Couples.Remove(couple);
            await _context.SaveChangesAsync();
            return Results.Ok();
        }
        return Results.NotFound();
    }

    // User methods
    public async Task<IResult> GetUser(int userId) {
        User? user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user != null) {
            return Results.Ok(user);
        }
        return Results.NotFound();
    }
    public async Task<IResult> CreateUser(string name) {
        User newUser = new User { Name = name };
        _context.Users.Add(newUser);
        await _context.SaveChangesAsync();
        return Results.Ok(newUser);
    }
    public async Task<IResult> UpdateUser(int userId, string name) {
        User? user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user != null) {
            user.Name = name;
            await _context.SaveChangesAsync();
            return Results.Ok(user);
        }
        return Results.NotFound();
    }
    public async Task<IResult> DeleteUser(int userId) {
        User? user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user != null) {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return Results.Ok();
        }
        return Results.NotFound();
    }
}