using System.Collections.Concurrent;
using BluffMasters.Domain.Entities;
using BluffMasters.Domain.Services;

namespace BluffMasters.Application.Services
{
    public class GameService
    {
        private static readonly ConcurrentDictionary<string, RoomService> _gameLobbies = new();
        private readonly ILogger<GameService> _log;

        public GameService(ILogger<GameService> log)
        {
            _log = log;
        }

        #region game lobby management
        public string CreateGameLobby(string playerName)
        {
            if (string.IsNullOrEmpty(playerName)) return string.Empty;

            string gameLobbyId = Guid.NewGuid().ToString();

            if (!_gameLobbies.TryAdd(gameLobbyId, new RoomService())) return string.Empty;

            if (_gameLobbies.TryGetValue(gameLobbyId, out var gameLobbyManager))
            {
                gameLobbyManager.PlayersAtTable.Add(new Player { Username = playerName });

                return gameLobbyId;
            }

            return string.Empty;
        }

        public bool JoinGameLobby(string gameLobbyId, string playerName)
        {
            if (string.IsNullOrEmpty(gameLobbyId) || string.IsNullOrEmpty(playerName)) return false;

            if (_gameLobbies.TryGetValue(gameLobbyId, out var gameLobbyManager))
            {
                gameLobbyManager.PlayersAtTable.Add(new Player { Username = playerName });
                // Satrt game if there are at least 2 players at the table
                if (gameLobbyManager.PlayersAtTable.Count > 1 && !gameLobbyManager.IsGameRunning)
                    gameLobbyManager.StartGame();

                return true;
            }

            return false;
        }

        public bool LeaveGameLobby(string gameLobbyId, string playerName)
        {
            if (string.IsNullOrEmpty(gameLobbyId) || string.IsNullOrEmpty(playerName)) return false;

            if (_gameLobbies.TryGetValue(gameLobbyId, out var gameLobbyManager))
            {
                // First autofolds, if he was the current player move to next player
                if (playerName == gameLobbyManager.CurrentPlayer.Username)
                {
                    gameLobbyManager.CurrentPlayer = gameLobbyManager.GetNextPlayer(gameLobbyManager.CurrentPlayer);
                }
                
                gameLobbyManager.PlayersPlaying.RemoveAll(player => player.Username == playerName);
                // Than leave table
                gameLobbyManager.PlayersAtTable.RemoveAll(player => player.Username == playerName);

                if (gameLobbyManager.PlayersAtTable.Count < 2)
                {
                    // If not enough players stop the lobby
                    gameLobbyManager.StopGame();
                }
                
                return true;
            }

            return false;
        }
        #endregion

        #region game management
        public List<Card> GetPlayerHand(string gameLobbyId, string playerName)
        {
            if (_gameLobbies.TryGetValue(gameLobbyId, out var gameLobbyManager))
            {
                return gameLobbyManager.PlayersAtTable
                    .FirstOrDefault(player => player.Username == playerName, new Player()).Cards;
            }
            return new List<Card>();
        }

        public void OnPlayerAction(PlayerAction PlayerAction)
        {
            if (_gameLobbies.TryGetValue(PlayerAction.GameLobbyId, out var gameLobbyManager))
            {
                gameLobbyManager.PlayerAction(PlayerAction);
            }
        }
        #endregion

        #region utility methods
        public List<string> GetGameLobbies()
        {
            List<string> gameLobbies = _gameLobbies.Keys.ToList();

            return gameLobbies;
        }

        public GameState GetCurrentGameState(string gameLobbyId)
        {
            if (_gameLobbies.TryGetValue(gameLobbyId, out var gameLobbyManager))
            {
                // TODO: Using DTO instead of the model
                GameState gameState = new()
                {
                    PlayersInLobby = gameLobbyManager.PlayersAtTable.Select(x => x.Username).ToList(),
                    PlayersPlaying = gameLobbyManager.PlayersPlaying.Select(x => x.Username).ToList(),
                    CurrentPlayer = gameLobbyManager.CurrentPlayer.Username,
                    SmallBlind = gameLobbyManager.SmallBlind.Username,
                    BigBlind = gameLobbyManager.BigBlind.Username,
                    Winner = gameLobbyManager.Winner.Username,
                    CardsOnDeck = gameLobbyManager.CardsOnDeck,
                    Pot = gameLobbyManager.Pot,
                    CurrentBet = gameLobbyManager.CurrentBet,
                    LastAction = gameLobbyManager.LastAction,
                    CurrentGameStage = gameLobbyManager.GameState,
                    IsGameRunning = gameLobbyManager.IsGameRunning
                };

                _log.LogInformation
                    ($"The following table state is transferred to lobby [{gameLobbyId}]:\n" + 
                    gameState.ToString());

                return gameState;
            }
            return new GameState();
        }

        public string LocatePlayersLobby(string playerName)
        {
            foreach (var lobby in _gameLobbies)
            {
                if (lobby.Value.PlayersAtTable.Any(player => player.Username == playerName))
                {
                    return lobby.Key;
                }
            }
            return string.Empty;
        }
        #endregion

    }
}
