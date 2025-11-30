using BluffMasters.API.DTOs;
using BluffMasters.Application.Models;
using BluffMasters.Domain;
using BluffMasters.Domain.Entities;
using BluffMasters.Domain.Services;
using BluffMasters.Infrastructure.Persistance.Repositories;
using System.Collections.Concurrent;
using static System.Net.Mime.MediaTypeNames;

namespace BluffMasters.Application.Services
{
    public class GameService
    {
        private static readonly ConcurrentDictionary<string, RoomService> _gameRooms = new();
        private readonly ILogger<GameService> _log;
        private readonly IServiceProvider _serviceProvider;

        public GameService(ILogger<GameService> log, IServiceProvider serviceProvider)
        {
            _log = log;
            _serviceProvider = serviceProvider;
        }

        #region Game Lobby Management
        public async Task<string> CreateGameRoom(string playerName, int bigBlindBet)
        {
            if (string.IsNullOrEmpty(playerName)) return string.Empty;

            string roomId = Guid.NewGuid().ToString();

            if (!_gameRooms.TryAdd(roomId, new RoomService() { RoomHost = playerName, RoomId = roomId, BigBlindBet = bigBlindBet } )) 
                return string.Empty;

            if (_gameRooms.TryGetValue(roomId, out var roomService))
            {
                using var scope = _serviceProvider.CreateScope();
                var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
                User? user = await userRepository.GetByUsernameAsync(playerName);

                if (user != null)
                {
                    roomService.PlayersInRoom.Add(new Player 
                    { 
                        Username = playerName,
                        Chips = user.AccountBalance,
                        AvatarUrl = user.AvatarUrl ?? "/avatars/unknown.png"
                    });
                }

                return roomId;
            }

            return string.Empty;
        }

        public async Task<bool> JoinGameRoom(string roomId, string playerName)
        {
            if (string.IsNullOrEmpty(roomId) || string.IsNullOrEmpty(playerName)) return false;

            if (_gameRooms.TryGetValue(roomId, out var roomService))
            {
                using var scope = _serviceProvider.CreateScope();
                var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
                User? user = await userRepository.GetByUsernameAsync(playerName);
                if (user == null) return false;

                roomService.PlayersInRoom.Add(new Player 
                {
                    Username = playerName,
                    Chips = user.AccountBalance,
                    AvatarUrl = user.AvatarUrl ?? "/avatars/unknown.png"
                });

                // Start game if there are at least 2 players at the table and the game is not already running
                if (roomService.PlayersInRoom.Count > 1 && !roomService.IsGameRunning)
                    roomService.StartRoom();

                return true;
            }

            return false;
        }

        public bool LeaveGameRoom(string roomId, string playerName)
        {
            if (string.IsNullOrEmpty(roomId) || string.IsNullOrEmpty(playerName)) return false;

            if (_gameRooms.TryGetValue(roomId, out var roomService))
            {
                // First autofolds: his chips get lost 
                roomService.Pot += roomService.PlayersInRoom.FirstOrDefault(player => playerName == player.Username)!.TotalBet;

                // If he was the current player move to next player
                if (playerName == roomService.CurrentPlayer.Username)
                    roomService.CurrentPlayer = roomService.GetNextPlayer(roomService.CurrentPlayer);

                // If he was the small blind small, get the next player as smallblind
                if (playerName == roomService.SmallBlind.Username)
                    roomService.SmallBlind = roomService.GetNextPlayer(roomService.SmallBlind);

                // Than leave table
                roomService.PlayersInRoom.RemoveAll(player => player.Username == playerName);

                if (roomService.PlayersInRoom.Count == 0)
                {
                    // If 0 players delete the room
                    _gameRooms.TryRemove(roomId, out _);
                    _log.LogInformation($"Game room [{roomId}] deleted - no players remaining");
                }
                else if (roomService.PlayersInRoom.Count < 2)
                {
                    // If not enough players stop the lobby
                    roomService.StopRoom();
                }

                return true;
            }

            return false;
        }
        #endregion Game Lobby Management

        #region Game Room Management
        public List<Card> GetPlayerHand(string gameRoomId, string playerName)
        {
            if (_gameRooms.TryGetValue(gameRoomId, out var roomService))
            {
                return roomService.PlayersInRoom
                    .FirstOrDefault(player => player.Username == playerName, new Player()).Cards;
            }
            return new List<Card>();
        }

        public void OnPlayerAction(string roomId, PlayerAction PlayerAction)
        {
            if (_gameRooms.TryGetValue(roomId, out var roomService))
            {
                roomService.PlayerAction(PlayerAction);
            }
        }

        public void StartNextRound(string roomId)
        {
            if (_gameRooms.TryGetValue(roomId, out var roomService))
            {
                // Only start next round if we are in RoundEnd stage
                if (roomService.GameStage == GameStage.RoundEnd)
                {
                    roomService.InitializeRound();
                }
            }
        }
        #endregion Game Room Management

        #region Utility Methods
        public List<RoomDetails> GetGameRoomList()
        {
            List<RoomDetails> gameLobbies = _gameRooms.Select(room =>
            {
                if (_gameRooms.TryGetValue(room.Key, out var roomService))
                {
                    // TODO: Using DTO instead of the model
                    RoomDetails roomDetail = new()
                    {
                        RoomId = room.Key,
                        PlayerCount = roomService.PlayersInRoom.Count,
                        IsRunning = roomService.IsGameRunning,
                        HostUsername = roomService.RoomHost,
                        BigBlindBet = roomService.BigBlindBet
                    };

                    return roomDetail;
                }
                return new RoomDetails() { RoomId = room.Key};
            }).ToList();

            return gameLobbies;
        }

        public RoomState GetCurrentRoomState(string roomId)
        {
            if (_gameRooms.TryGetValue(roomId, out var roomService))
            {
                var playersInRoomCopy = roomService.PlayersInRoom.Select(p => new Player
                {
                    Username = p.Username,
                    AvatarUrl = p.AvatarUrl,
                    Chips = p.Chips,
                    CurrentBet = p.CurrentBet,
                    TotalBet = p.TotalBet,
                    LastAction = p.LastAction,
                    IsActionCompleted = p.IsActionCompleted,
                    IsPlaying = p.IsPlaying,
                    Cards = new List<Card>(p.Cards) // Deep copy of cards
                }).ToList();

                RoomState gameState = new()
                {
                    PlayersInRoom = playersInRoomCopy,
                    CurrentPlayer = roomService.CurrentPlayer.Username,
                    SmallBlind = roomService.SmallBlind.Username,
                    BigBlind = roomService.BigBlind.Username,
                    CardsOnDeck = roomService.CardsOnDeck,
                    Pot = roomService.Pot,
                    CurrentBet = roomService.CurrentBet,
                    LastAction = roomService.LastAction,
                    CurrentGameStage = roomService.GameStage,
                    IsGameRunning = roomService.IsGameRunning,
                    BigBlindBet = roomService.BigBlindBet,
                    RoundResult = roomService.RoundResult
                };

                // Player cards are only revealed at the showdown or round end (security reasons)
                if (gameState.CurrentGameStage != GameStage.Showdown && gameState.CurrentGameStage != GameStage.RoundEnd)
                {
                    foreach (var player in gameState.PlayersInRoom)
                    {
                        player.Cards = new List<Card>();
                    }
                }

                _log.LogInformation
                    ($"The following table state is transferred to lobby [{roomId}]:\n" + 
                    gameState.ToString());

                return gameState;
            }
            return new RoomState();
        }

        public string LocatePlayersLobby(string playerName)
        {
            foreach (var lobby in _gameRooms)
            {
                if (lobby.Value.PlayersInRoom.Any(player => player.Username == playerName))
                {
                    return lobby.Key;
                }
            }
            return string.Empty;
        }
        #endregion Utility Methods

    }
}
