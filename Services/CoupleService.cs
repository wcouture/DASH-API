using System.Net.NetworkInformation;
using Microsoft.EntityFrameworkCore;

public class CoupleService : ICoupleDataService {
    private readonly DASHDataContext _context;
    
    public CoupleService(DASHDataContext context) {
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
        return Results.NoContent();
    }

    public Task<int?> FindCoupleId(int userId, CancellationToken cancellationToken) {
        return _context.Couples
            .Where(c => c.User1Id == userId || c.User2Id == userId)
            .Select(c => (int?)c.CoupleId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> UpdateAnniversary(int coupleId, int userId, DateOnly? anniversaryDate, CancellationToken cancellationToken)
    {
        var updated = await _context.Couples
            .Where(c => c.CoupleId == coupleId && (c.User1Id == userId || c.User2Id == userId))
            .ExecuteUpdateAsync(setters => setters.SetProperty(c => c.AnniversaryDate, anniversaryDate), cancellationToken);
        return updated > 0;
    }

    public async Task<IResult> CreateCouple(int user1Id, int user2Id, CancellationToken cancellationToken){
        User? user1 = await _context.Users.FirstOrDefaultAsync(u => u.UserId == user1Id, cancellationToken);
        if (user1 == null) {
            return Results.BadRequest($"User with ID {user1Id} does not exist.");
        }
        User? user2 = await _context.Users.FirstOrDefaultAsync(u => u.UserId == user2Id, cancellationToken);
        if (user2 == null) {
            return Results.BadRequest($"User with ID {user2Id} does not exist.");
        }

        Couple? duplicateCouple = await _context.Couples.FirstOrDefaultAsync(c => c.User1Id == user1Id && c.User2Id == user2Id, cancellationToken);
        if (duplicateCouple != null) {
            return Results.BadRequest("Couple already exists.");
        }

        Couple? inverseCouple = await _context.Couples.FirstOrDefaultAsync(c => c.User1Id == user2Id && c.User2Id == user1Id, cancellationToken);
        if (inverseCouple != null) {
            return Results.BadRequest("Couple already exists.");
        }

        Couple? notSingle = await _context.Couples.FirstOrDefaultAsync(c => c.User1Id == user1Id || c.User2Id == user1Id || c.User1Id == user2Id || c.User2Id == user2Id, cancellationToken);
        if (notSingle != null) {
            return Results.BadRequest("One of the users is already in a couple.");
        }

        Couple newCouple = new Couple { User1Id = user1Id, User2Id = user2Id };
        _context.Couples.Add(newCouple);
        await _context.SaveChangesAsync(cancellationToken);

        // Delete all couple requests associated with these two users
        await DeleteCoupleRequestsByUsers(user1Id, user2Id, cancellationToken);

        return Results.Ok(newCouple);
    }
    public async Task<IResult> DeleteCouple(int coupleId) {
        Couple? couple = await _context.Couples.FirstOrDefaultAsync(c => c.CoupleId == coupleId);
        if (couple != null) {
            _context.Couples.Remove(couple);
            await _context.SaveChangesAsync();
            return Results.Ok();
        }
        return Results.NoContent();
    }

    // User methods
    public async Task<IResult> GetUser(int userId) {
        User? user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user != null) {
            return Results.Ok(user);
        }
        return Results.NoContent();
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
        return Results.NoContent();
    }
    public async Task<IResult> DeleteUser(int userId) {
        User? user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user != null) {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return Results.Ok();
        }
        return Results.NoContent();
    }

    // Couple Request methods
    public async Task<IResult> GetCoupleRequest(int userId) {
        var requests = await _context.CoupleRequests
            .Where(r => r.UserIdTo == userId)
            .ToListAsync();
        
        return Results.Ok(requests);
    }

    public async Task<IResult> SendCoupleRequest(int userIdFrom, int userIdTo) {
        // Validate both users exist
        User? userFrom = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userIdFrom);
        if (userFrom == null) {
            return Results.BadRequest($"User with ID {userIdFrom} does not exist.");
        }

        User? userTo = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userIdTo);
        if (userTo == null) {
            return Results.BadRequest($"User with ID {userIdTo} does not exist.");
        }

        // Check if either user is already in a couple
        Couple? userFromCouple = await _context.Couples.FirstOrDefaultAsync(
            c => c.User1Id == userIdFrom || c.User2Id == userIdFrom);
        if (userFromCouple != null) {
            return Results.BadRequest($"User {userIdFrom} is already in a couple.");
        }

        Couple? userToCouple = await _context.Couples.FirstOrDefaultAsync(
            c => c.User1Id == userIdTo || c.User2Id == userIdTo);
        if (userToCouple != null) {
            return Results.BadRequest($"User {userIdTo} is already in a couple.");
        }

        // Check if request already exists
        CoupleRequest? existingRequest = await _context.CoupleRequests.FirstOrDefaultAsync(
            r => r.UserIdFrom == userIdFrom && r.UserIdTo == userIdTo);
        if (existingRequest != null) {
            return Results.BadRequest("Request already sent to this user.");
        }

        CoupleRequest newRequest = new CoupleRequest { UserIdFrom = userIdFrom, UserIdTo = userIdTo };
        _context.CoupleRequests.Add(newRequest);
        await _context.SaveChangesAsync();
        
        return Results.Ok(newRequest);
    }

    public async Task<IResult> DeleteCoupleRequestsByUsers(int user1Id, int user2Id, CancellationToken cancellationToken = default) {
        var requests = await _context.CoupleRequests
            .Where(r => (r.UserIdFrom == user1Id || r.UserIdTo == user1Id) &&
                       (r.UserIdFrom == user2Id || r.UserIdTo == user2Id))
            .ToListAsync(cancellationToken);

        if (requests.Count > 0) {
            _context.CoupleRequests.RemoveRange(requests);
            await _context.SaveChangesAsync(cancellationToken);
        }

        return Results.Ok();
    }
}