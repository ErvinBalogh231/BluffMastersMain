# ?? BluffMasters - Texas Hold'em Poker Backend

## ?? Table of Contents
- [Overview](#overview)
- [Features](#features)
- [Technology Stack](#technology-stack)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Installation and Running](#installation-and-running)
- [API Documentation](#api-documentation)
- [SignalR Hub Events](#signalr-hub-events)
- [Game Logic](#game-logic)
- [Database](#database)
- [Authentication and Authorization](#authentication-and-authorization)
- [Configuration](#configuration)

---

## ?? Overview

**BluffMasters** is a real-time, multiplayer Texas Hold'em poker game backend application built with .NET 8 and SignalR technology. The application provides a complete poker gaming experience, including room management, game logic, hand evaluation, and real-time communication.

### Key Features
- ?? Complete Texas Hold'em poker implementation
- ?? Real-time game state synchronization with SignalR
- ?? Multiplayer support with dynamic room management
- ?? Professional hand ranking and winner determination
- ?? JWT-based authentication and authorization
- ?? SQL Server database integration
- ?? Detailed logging with Serilog

---

## ? Features

### Game Features
- ? Create and join game rooms
- ? Support for 2-10 players per table
- ? Complete Texas Hold'em game stages (PreFlop, Flop, Turn, River, Showdown)
- ? Betting actions: Fold, Check, Call, Raise, Bet
- ? Automatic small and big blind management
- ? Pot management and chip calculations
- ? Professional hand ranking (from Royal Flush to High Card)
- ? Tie-breaking with detailed logic
- ? Automatic end-of-round settlement and new round initialization

### User Features
- ? User registration and login
- ? Profile management with avatar URL
- ? Balance tracking
- ? JWT token-based session management

### Technical Features
- ? Real-time communication with SignalR WebSocket
- ? Thread-safe game state management with ConcurrentDictionary
- ? Entity Framework Core ORM
- ? Repository pattern
- ? Dependency Injection
- ? Structured logging

---

## ??? Technology Stack

### Backend Framework
- **.NET 8.0** - Latest .NET platform
- **ASP.NET Core** - Web API and middleware

### Real-Time Communication
- **SignalR** - WebSocket-based real-time communication
- **JSON Protocol** - With enum serialization support

### Database
- **Entity Framework Core 9.0.8** - ORM
- **SQL Server** - Relational database
- **EF Migrations** - Database version control

### Authentication
- **JWT Bearer Token** - Stateless authentication
- **System.IdentityModel.Tokens.Jwt** - Token generation and validation
- **BCrypt** - Password hashing (in PasswordHasherService)

### Logging
- **Serilog.AspNetCore 9.0.0** - Structured logging

### Other
- **CORS** - Cross-Origin Resource Sharing for Angular frontend

---

## ??? Architecture

The project follows **Clean Architecture** principles with three main layers:

### 1?? Domain Layer (Business Logic Core)
```
Domain/
??? Entities/          # Entities (Player, Card, RoundResult, HandEvaluation)
??? Services/          # Domain services (RoomService, DeckManager, HandRankingService)
??? Utils/             # Utility classes (HandEvaluationComparer)
??? Enums.cs          # Enumerations (Hand, GameStage, ActionType, Suit, Value)
```

**Responsibilities:**
- Game entities and rules
- Poker hand evaluation algorithm
- Deck management and shuffling
- Room state management

### 2?? Application Layer (Application Logic)
```
Application/
??? Services/          # Application services (GameService, UserConnectionService)
??? Models/           # Application models (User, Credentials, RegistrationData)
```

**Responsibilities:**
- Game room management
- User connection mapping
- Business process coordination

### 3?? Infrastructure Layer (Technical Implementations)
```
Infrastructure/
??? SignalR/          # SignalR Hub (GameHub)
??? Identity/         # Authentication (JwtService, PasswordHasherService)
??? Persistance/      # Database (ApplicationDbContext, Repositories, Migrations)
```

**Responsibilities:**
- Real-time communication
- Database operations
- Authentication and authorization
- JWT token management

### 4?? API Layer (Presentation Layer)
```
API/
??? Controllers/      # REST API controllers (AuthController, RegistrationController)
??? DTOs/            # Data Transfer Objects (RoomState, PlayerAction, RoomDetails, etc.)
```

**Responsibilities:**
- HTTP endpoints
- Request/Response handling
- DTO conversions

---

## ?? Project Structure

```
BluffMasters/
?
??? Program.cs                          # Application entry point
??? appsettings.json                   # Configuration
?
??? API/
?   ??? Controllers/
?   ?   ??? AuthController.cs         # Login, token validation
?   ?   ??? RegistrationController.cs # User registration
?   ??? DTOs/
?       ??? RoomState.cs              # Game state DTO
?       ??? PlayerAction.cs           # Player action DTO
?       ??? RoomDetails.cs            # Room details DTO
?       ??? AuthResponse.cs           # Auth response DTO
?       ??? UserInfoResponse.cs       # User info DTO
?
??? Application/
?   ??? Services/
?   ?   ??? GameService.cs            # Central game coordinator
?   ?   ??? UserConnectionService.cs  # SignalR connection management
?   ??? Models/
?       ??? User.cs                   # User model
?       ??? Credentials.cs            # Login credentials
?       ??? RegistrationData.cs       # Registration data
?
??? Domain/
?   ??? Entities/
?   ?   ??? Player.cs                 # Player entity
?   ?   ??? Card.cs                   # Card entity
?   ?   ??? RoundResult.cs            # Round result
?   ?   ??? HandEvaluation.cs         # Hand evaluation
?   ??? Services/
?   ?   ??? RoomService.cs            # Room state and logic
?   ?   ??? DeckManager.cs            # Deck management
?   ?   ??? HandRankingService.cs     # Hand ranking
?   ??? Utils/
?   ?   ??? HandEvaluationComparer.cs # Hand comparison
?   ??? Enums.cs                      # All enumerations
?
??? Infrastructure/
    ??? SignalR/
    ?   ??? GameHub.cs                # SignalR Hub (WebSocket)
    ??? Identity/
    ?   ??? IJwtService.cs            # JWT interface
    ?   ??? JwtService.cs             # JWT token service
    ?   ??? PasswordHasherService.cs  # Password hashing
    ??? Persistance/
        ??? ApplicationDbContext.cs    # EF DbContext
        ??? Repositories/
        ?   ??? IUserRepository.cs     # Repository interface
        ?   ??? UserRepository.cs      # User repository
        ??? Migrations/                # EF migration files
```

---

## ?? Installation and Running

### Prerequisites
- **.NET 8 SDK** installed
- **SQL Server** (LocalDB or full version)
- **Visual Studio 2022** or **VS Code** (optional)
- **Git** for version control

### 1. Clone the Project
```bash
git clone <repository-url>
cd BluffMasters
```

### 2. Configure Settings File
Create an `appsettings.json` file in the root directory:

```json
{
  "ConnectionStrings": {
    "ApplicationDbContext": "Server=(localdb)\\mssqllocaldb;Database=BluffMastersDB;Trusted_Connection=true;MultipleActiveResultSets=true"
  },
  "Jwt": {
    "Secret": "your-super-secret-key-min-32-characters-long",
    "Issuer": "BluffMastersAPI",
    "ExpirationInMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### 3. Database Migration
```bash
dotnet ef database update
```

### 4. Install Dependencies
```bash
dotnet restore
```

### 5. Run the Application
```bash
dotnet run
```

The application starts at: `https://localhost:7XXX` and `http://localhost:5XXX`

### 6. SignalR Endpoint
WebSocket connection: `wss://localhost:7XXX/gameHub`

---

## ?? API Documentation

### Authentication Endpoints

#### POST `/api/auth/login`
User login with JWT token generation.

**Request Body:**
```json
{
  "username": "player1",
  "password": "password123"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "username": "player1",
  "isAuthenticated": true
}
```

**Response (401 Unauthorized):**
```json
{
  "message": "Invalid credentials"
}
```

---

#### GET `/api/auth/verify`
Token validation (protected endpoint).

**Headers:**
```
Authorization: Bearer <jwt-token>
```

**Response (200 OK):**
```json
true
```

---

#### GET `/api/auth/me`
Current authenticated user information.

**Headers:**
```
Authorization: Bearer <jwt-token>
```

**Response (200 OK):**
```json
{
  "username": "player1",
  "avatarUrl": "/avatars/player1.png",
  "accountBalance": 10000
}
```

---

### Registration Endpoints

#### POST `/api/registration/register`
New user registration.

**Request Body:**
```json
{
  "username": "newplayer",
  "email": "newplayer@example.com",
  "password": "securePassword123"
}
```

**Response (200 OK):**
```json
{
  "success": true,
  "message": "Registration successful"
}
```

---

## ?? SignalR Hub Events

### Connection
Every player automatically connects to the hub after authentication.

```csharp
// Automatic events
OnConnectedAsync()    // Connection established
OnDisconnectedAsync() // Connection lost
```

---

### Server ? Client Events

#### `ReceiveGameRoomList`
List of open game rooms.
```typescript
connection.on("ReceiveGameRoomList", (rooms: RoomDetails[]) => {
  console.log("Available rooms:", rooms);
});
```

**RoomDetails:**
```json
{
  "roomId": "guid-string",
  "playerCount": 3,
  "isRunning": true,
  "hostUsername": "player1",
  "bigBlindBet": 100
}
```

---

#### `ReceiveRoomId`
Room ID received after room creation.
```typescript
connection.on("ReceiveRoomId", (roomId: string) => {
  console.log("Joined room:", roomId);
});
```

---

#### `ReceiveRoomState`
Complete game state synchronization.
```typescript
connection.on("ReceiveRoomState", (state: RoomState) => {
  console.log("Game state updated:", state);
});
```

**RoomState:**
```json
{
  "playersInRoom": [
    {
      "username": "player1",
      "avatarUrl": "/avatars/player1.png",
      "chips": 9500,
      "currentBet": 100,
      "totalBet": 100,
      "lastAction": "Bet",
      "isActionCompleted": true,
      "isPlaying": true,
      "cards": []
    }
  ],
  "currentPlayer": "player2",
  "smallBlind": "player1",
  "bigBlind": "player2",
  "cardsOnDeck": [
    {"suit": "HEARTS", "value": "ACE"},
    {"suit": "DIAMONDS", "value": "KING"}
  ],
  "pot": 300,
  "currentBet": 100,
  "lastAction": "Bet",
  "currentGameStage": "Flop",
  "isGameRunning": true,
  "bigBlindBet": 100,
  "roundResult": {
    "winnerName": "",
    "winningCards": [],
    "winningHand": "Nothing"
  }
}
```

---

#### `ReceivePlayerHand`
Player's own cards (sent only to their client).
```typescript
connection.on("ReceivePlayerHand", (cards: Card[]) => {
  console.log("Your hand:", cards);
});
```

**Cards:**
```json
[
  {"suit": "SPADES", "value": "ACE"},
  {"suit": "CLUBS", "value": "KING"}
]
```

---

#### `InvalidRoomId`
Attempted to join with an invalid room ID.
```typescript
connection.on("InvalidRoomId", () => {
  alert("Room not found!");
});
```

---

### Client ? Server Events

#### `GetGameRoomList`
Request list of open rooms.
```typescript
await connection.invoke("GetGameRoomList");
```

---

#### `CreateGameRoom`
Create a new game room.
```typescript
await connection.invoke("CreateGameRoom", bigBlindBet);
```

**Parameters:**
- `bigBlindBet: number` - Big blind amount (small blind is half of this)

---

#### `JoinGameRoom`
Join an existing room.
```typescript
await connection.invoke("JoinGameRoom", roomId);
```

**Parameters:**
- `roomId: string` - GUID format room identifier

---

#### `LeaveGameRoom`
Leave the current room.
```typescript
await connection.invoke("LeaveGameRoom");
```

---

#### `PlayerAction`
Send player action.
```typescript
const action = {
  action: "Raise",  // Fold, Check, Call, Raise, Bet
  bet: 200
};
await connection.invoke("PlayerAction", action);
```

**PlayerAction:**
```json
{
  "action": "Raise",
  "bet": 200
}
```

**Action types:**
- `Fold` - Fold, exit the round
- `Check` - Pass (only when no active bet)
- `Call` - Match the current bet
- `Raise` - Increase the bet (bet contains the raise amount)
- `Bet` - Place a bet (bet contains the bet amount)

---

## ?? Game Logic

### Game Flow

#### 1. Room Creation / Joining
- Player creates a room or joins an existing one
- Minimum 2 players required to start
- Maximum 10 players per table

#### 2. Round Initialization (`InitializeRound`)
- Deck reshuffling
- Deal 2 cards to each player
- Random assignment of small and big blinds
- Initial bets deducted (small blind: bigBlindBet/2, big blind: bigBlindBet)

#### 3. Game Stages (`GameStage`)

**PreFlop** ? **Flop** ? **Turn** ? **River** ? **Showdown** ? **RoundEnd**

| Stage | Community Cards | Description |
|-------|-----------------|-------------|
| PreFlop | 0 | Initial betting round |
| Flop | 3 | Three community cards dealt |
| Turn | 4 | Fourth community card |
| River | 5 | Fifth (final) community card |
| Showdown | 5 | Hand reveal and winner determination |
| RoundEnd | 5 | Result display, 5-second wait |

#### 4. Player Actions
Each player takes their turn (`CurrentPlayer`) and can choose:

- **Fold** - Fold, exit the round
- **Check** - Pass (only if no active bet)
- **Call** - Match the current bet
- **Raise** - Increase the bet
- **Bet** - Place a bet (if no bet in current stage)

#### 5. Stage Transition
- When all active players complete their action ? next stage
- Pot updated, bets reset
- Community cards dealt (Flop: 3, Turn: 1, River: 1)

#### 6. Winner Determination (`HandRankingService`)
- At Showdown stage or when only 1 player remains
- Find best 5-card combination (2 hole + 5 community)
- Hand ranking algorithm
- Winner found and pot awarded

#### 7. Automatic New Round
- 5-second delay for animations
- Automatic `InitializeRound()` call
- New cards dealt, blinds rotated

---

### Hand Ranking

The `HandRankingService` contains the poker hand evaluation algorithm:

#### Hand Types (strength order)
1. **Royal Flush** (10) - A, K, Q, J, 10 of same suit
2. **Straight Flush** (9) - 5 consecutive cards of same suit
3. **Four of a Kind** (8) - 4 cards of same value
4. **Full House** (7) - 3 of a kind + pair
5. **Flush** (6) - 5 cards of same suit
6. **Straight** (5) - 5 consecutive cards
7. **Three of a Kind** (4) - 3 cards of same value
8. **Two Pair** (3) - 2 pairs
9. **One Pair** (2) - 1 pair
10. **High Card** (1) - Highest card

#### Tie-Breaking
When two players have the same hand type, detailed comparison:
- **DetailedRank list** - Evaluates cards in priority order
- **HandEvaluationComparer** - Lexicographic comparison

**Examples:**
- Two pair: [higher pair, lower pair, kicker]
- Full house: [three of a kind value, pair value]

#### Combination Generation
- All possible 5-card combinations from 7 cards (2 hole + 5 community)
- Selects the strongest among all
- Optimized algorithm (C(7,5) = 21 combinations)

---

### Blinds and Betting Management

#### Blinds
- **Small Blind (SB)** - `BigBlindBet / 2`
- **Big Blind (BB)** - `BigBlindBet`
- Blinds automatically deducted at round start
- Blinds randomly rotated

#### Betting
- **CurrentBet** - Current highest bet in the stage
- **TotalBet** - Player's total bet for the entire round
- **CurrentBet (player)** - Player's bet in current stage
- **Pot** - Total sum of all bets

**Calculation example (Raise):**
```csharp
CurrentPlayer.CurrentBet = playerAction.Bet;           // Raise amount
CurrentPlayer.TotalBet += playerAction.Bet;            // Add to total bet
CurrentPlayer.Chips -= playerAction.Bet;               // Deduct from chips
CurrentBet += playerAction.Bet;                        // Increase room bet
PlayersPlaying.ForEach(p => p.IsActionCompleted = false); // Must bet again
```

---

### Room State Management

#### `RoomService` Responsibilities
- Player tracking
- Deck management (`DeckManager`)
- Stage transitions
- Action processing
- Next player determination

#### Thread Safety
- `ConcurrentDictionary<string, RoomService>` in `GameService`
- Synchronized access to rooms
- SignalR automatic connection management

---

## ?? Database

### Entity Framework Core

#### ApplicationDbContext
```csharp
public class ApplicationDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
}
```

#### User Entity
| Field | Type | Description |
|-------|------|-------------|
| Id | int | Primary Key |
| Username | string | Unique username |
| Email | string | Email address |
| PasswordHash | string | Hashed password |
| AvatarUrl | string | Profile picture URL |
| AccountBalance | int | Chip balance |

#### Migrations
```bash
# Create new migration
dotnet ef migrations add MigrationName

# Apply migration
dotnet ef database update

# Rollback migration
dotnet ef database update PreviousMigration
```

---

## ?? Authentication and Authorization

### JWT Token-Based Auth

#### Token Generation
```csharp
public string GenerateToken(string username)
{
    var claims = new[]
    {
        new Claim(ClaimTypes.Name, username),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSecret));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: _jwtIssuer,
        claims: claims,
        expires: DateTime.Now.AddMinutes(60),
        signingCredentials: creds
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
}
```

#### SignalR Auth
- Token passed in query string: `?access_token=<jwt>`
- Middleware automatically validates
- `[Authorize]` attribute on `GameHub`

#### REST API Auth
- `Authorization: Bearer <jwt>` header
- `[Authorize]` attribute on controller methods

### Password Security
- **BCrypt** based hashing
- `PasswordHasherService` - hash and verify methods
- Salt automatically generated

---

## ?? Configuration

### appsettings.json Structure

```json
{
  "ConnectionStrings": {
    "ApplicationDbContext": "SQL Server connection string"
  },
  "Jwt": {
    "Secret": "Minimum 32 character long key",
    "Issuer": "API name",
    "ExpirationInMinutes": 60
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "Console"
      },
      {
        "Name": "File",
        "Args": {
          "path": "Logs/log-.txt",
          "rollingInterval": "Day"
        }
      }
    ]
  }
}
```

### CORS Configuration
```csharp
builder.Services.AddCors(o =>
{
    o.AddPolicy("MyPolicy", p => p
        .WithOrigins("http://localhost:4200") // Angular frontend
        .AllowAnyHeader()
        .AllowCredentials()
    );
});
```

### Dependency Injection
```csharp
// Singleton services (stateful)
builder.Services.AddSingleton<UserConnectionService>();
builder.Services.AddSingleton<GameService>();
builder.Services.AddSingleton<IJwtService, JwtService>();

// Scoped services (request scope)
builder.Services.AddScoped<IUserRepository, UserRepository>();

// DbContext (scoped)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
```

---

## ?? Logging

### Serilog Configuration
The project uses structured logging:

```csharp
builder.Host.UseSerilog((hostingContext, loggerConfiguration) => 
    loggerConfiguration.ReadFrom.Configuration(hostingContext.Configuration));
```

### Log Levels
- **Information** - General information (player connection, room creation)
- **Warning** - Warnings
- **Error** - Errors
- **Debug** - Developer information

### Example Logs
```csharp
_log.LogInformation($"Player [{username}] joined room [{roomId}]");
_log.LogInformation($"Game room [{roomId}] [{bigBlindBet/2}/{bigBlindBet}] created");
_log.LogInformation($"Round ended in room [{roomId}], starting next round...");
```

---

## ?? Development Roadmap

### Planned Features
- [ ] Tournament mode
- [ ] Player statistics and history
- [ ] Side pot handling (for multiple all-ins)
- [ ] Chat functionality with SignalR
- [ ] Replay feature (round replay)
- [ ] Admin panel
- [ ] Ranking system and achievements

### Known Limitations
- ?? `RoomService.PlayersInRoom` - Need to switch to thread-safe data structure
- ?? `DeckManager` RNG - Implement cryptographic RNG
- ?? Side pot - Handle complex all-in situations

---

## ?? Contributing

### Development Environment
1. Fork the repository
2. Create feature branch (`git checkout -b feature/NewFeature`)
3. Commit changes (`git commit -m 'Add NewFeature'`)
4. Push to branch (`git push origin feature/NewFeature`)
5. Open Pull Request

### Coding Conventions
- Follow C# Naming Conventions
- XML documentation comments
- Unit tests for new features
- Follow Clean Code principles

---

## ?? License

This project is proprietary, all rights reserved.

---

## ?? Contact

**Developer:** [Your Name]  
**Email:** [Your Email]  
**GitHub:** [Your GitHub Profile]

---

## ?? Acknowledgments

- **Microsoft** - .NET 8 and Entity Framework Core
- **SignalR Team** - Excellent real-time communication library
- **Serilog** - Structured logging platform

---

**Last Updated:** 2024

**Version:** 1.0.0

---

*Made with ?? and ? for poker enthusiasts*