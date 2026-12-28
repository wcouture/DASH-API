# Turn-Based Games Implementation Summary

## Overview
Added complete support for turn-based games within the couples app, following the existing patterns used for the Questions feature.

## Files Created

### 1. **Models/Game.cs**
- `GameId`: Primary key (int)
- `Title`: Game title (string)
- `Description`: Game description (string)
- `GameIdentifier`: Unique game identifier string used to identify and register games
- Database has a unique index on `GameIdentifier` to prevent duplicate game registrations

### 2. **Models/GameRun.cs**
- `GameRunId`: Primary key (int)
- `GameId`: Foreign key to Game table
- `CoupleId`: Foreign key to Couple table
- `IsActive`: Boolean flag indicating if the game is currently active
- `GameState`: String field storing JSON game state data
- Cascading deletes configured for both Game and Couple relationships

### 3. **Services/IGameService.cs**
Interface defining the game service contract with the following methods:
- `RegisterGameAsync(title, description, gameId)`: Register a new game (idempotent)
- `StartGameAsync(coupleId, gameId)`: Create and start a new game run
- `GetGameRunAsync(coupleId, gameId)`: Retrieve active game run for couple
- `GetGameStateAsync(coupleId, gameId)`: Get the current game state JSON
- `UpdateGameStateAsync(coupleId, gameId, gameState)`: Update game state
- `EndGameAsync(coupleId, gameId)`: End/delete a game run

### 4. **Services/GameService.cs**
Implementation of `IGameService` with the following behavior:
- **RegisterGameAsync**: Checks if game with identifier exists; only adds if new (idempotent)
- **StartGameAsync**: Creates active game run record
- **GetGameRunAsync**: Returns only active game runs
- **GetGameStateAsync**: Retrieves state or throws if no active run
- **UpdateGameStateAsync**: Updates state only if game run exists
- **EndGameAsync**: Soft-deletes game run (removes the record)

### 5. **Controllers/GameController.cs**
REST API endpoints with request/response models:

#### Endpoints:
- `POST /game/register` - Register a new game
- `POST /game/start` - Start a new game run
- `GET /game/{coupleId}/{gameId}` - Get active game run
- `GET /game/{coupleId}/{gameId}/state` - Get game state
- `PUT /game/{coupleId}/{gameId}/state` - Update game state
- `DELETE /game/{coupleId}/{gameId}` - End a game

#### Request Models:
- `RegisterGameRequest`: title, description, gameId
- `StartGameRequest`: coupleId, gameId
- `UpdateGameStateRequest`: gameState (JSON string)

## Database Schema

### Games Table
```
- GameId (INTEGER PRIMARY KEY AUTOINCREMENT)
- Title (TEXT NOT NULL)
- Description (TEXT NOT NULL)
- GameIdentifier (TEXT NOT NULL UNIQUE)
```

### GameRuns Table
```
- GameRunId (INTEGER PRIMARY KEY AUTOINCREMENT)
- GameId (INTEGER NOT NULL, FK to Games)
- CoupleId (INTEGER NOT NULL, FK to Couples)
- IsActive (BOOLEAN NOT NULL)
- GameState (TEXT NOT NULL)
```

## Integration Points

### Updated Files:
1. **Models/DASHDataContext.cs**
   - Added `DbSet<Game>` and `DbSet<GameRun>`
   - Configured entity relationships in `OnModelCreating`

2. **Program.cs**
   - Registered `IGameService` with dependency injection

## Usage Flow

### Client-Side (Game Component):
1. Call `POST /game/register` with game details (one-time setup)
2. Call `POST /game/start` to begin a game instance
3. Call `GET /game/{coupleId}/{gameId}/state` to fetch current state
4. Call `PUT /game/{coupleId}/{gameId}/state` to update game progress
5. Call `DELETE /game/{coupleId}/{gameId}` to end the game

### Game State Management:
- Game state is stored as a JSON string in the `GameState` field
- Clients should serialize/deserialize their game logic as JSON
- Multiple couples can play the same game independently
- Only one active game run per couple per game is allowed

## Design Decisions

1. **Idempotent Registration**: Game registration checks for existing game by identifier, preventing duplicates
2. **Active Games Only**: Queries for game runs filter by `IsActive`, allowing for future feature expansion
3. **Soft Delete**: Ending a game removes the GameRun record (can be changed to soft-delete with timestamp if needed)
4. **JSON State Storage**: Game logic remains flexible and not bound to database schema
5. **Cascade Deletes**: Deleting a game or couple automatically cleans up related game runs

## Testing Checklist

- [ ] Register a game (verify idempotency)
- [ ] Start a game for a couple
- [ ] Retrieve game run by couple/game id
- [ ] Get and update game state
- [ ] End a game (verify removal)
- [ ] Verify only active games are returned
- [ ] Test error cases (game not found, etc.)
