# Couple Request Implementation Summary

## Files Created/Modified

### 1. **CoupleRequestController.cs** (NEW)
- **Route**: `/request`
- **Endpoints**:
  - `GET /request/{userId}` - Retrieves all couple requests for a specific user
  - `POST /request/send` - Sends a couple request from one user to another
  - Query parameters: `userIdFrom` and `userIdTo` for the POST endpoint

### 2. **DASHDataContext.cs** (MODIFIED)
- Added `DbSet<CoupleRequest> CoupleRequests { get; set; }` to enable database operations

### 3. **ICoupleDataService.cs** (MODIFIED)
- Added three new interface methods:
  - `GetCoupleRequest(int userId)` - Retrieves requests sent TO a user
  - `SendCoupleRequest(int userIdFrom, int userIdTo)` - Creates a new couple request
  - `DeleteCoupleRequestsByUsers(int user1Id, int user2Id)` - Deletes all requests between two users

### 4. **TestingCoupleService.cs** (MODIFIED)
- Implemented all three couple request methods
- Modified `CreateCouple()` to automatically delete all couple requests between the two users when a couple is formed
- Validation includes:
  - Both users must exist
  - Neither user can already be in a couple
  - Prevents duplicate requests

## Key Features

✅ **GET /request/{userId}** - Returns all couple requests received by a user
- Returns 404 if no requests found
- Returns list of `CoupleRequest` objects with `RequestId`, `UserIdFrom`, `UserIdTo`

✅ **POST /request/send** - Sends a new couple request
- Validates both users exist and are not already in couples
- Prevents duplicate requests to the same user
- Returns the created `CoupleRequest` object

✅ **Automatic Cleanup** - When a couple is formed
- All couple requests involving either of the two users are automatically deleted
- This keeps the database clean and prevents invalid requests

## Example Usage

```
# Get requests for user 2
GET /request/2

# Send a couple request from user 1 to user 2
POST /request/send?userIdFrom=1&userIdTo=2

# When users 1 and 2 form a couple
POST /couple
{
  "user1Id": 1,
  "user2Id": 2
}
# All CoupleRequest records where either user is 1 or 2 are deleted
```

## Validation & Error Handling

- ✅ User existence validation
- ✅ Couple status validation (users cannot already be in a couple)
- ✅ Duplicate request prevention
- ✅ Appropriate HTTP status codes (400, 404, 200)
