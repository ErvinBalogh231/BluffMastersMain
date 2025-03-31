using BluffMasters.Managers;
using BluffMasters.Models;
using BluffMasters.Enums;
using System.Collections.Concurrent;

namespace BluffMasters.Services
{
    public class GameService
    {
        private static readonly ConcurrentDictionary<string, GameLobbyManager> _gameLobbies = new();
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

            if (_gameLobbies.TryAdd(gameLobbyId, new GameLobbyManager()))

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
                return true;
            }

            return false;
        }

        public bool LeaveGameLobby(string gameLobbyId, string playerName)
        {
            if (string.IsNullOrEmpty(gameLobbyId) || string.IsNullOrEmpty(playerName)) return false;

            if (_gameLobbies.TryGetValue(gameLobbyId, out var gameLobbyManager))
            {
                gameLobbyManager.PlayersAtTable.RemoveAll(player => player.Username == playerName);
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
            _log.LogInformation($"The following game lobbies are available:\n {string.Join(";\n", gameLobbies)}");

            return gameLobbies;
        }

        public GameState GetCurrentGameState(string gameLobbyId)
        {
            if (_gameLobbies.TryGetValue(gameLobbyId, out var gameLobbyManager))
            {
                GameState gameState = new()
                {
                    PlayerList = gameLobbyManager.PlayersAtTable.Select(x => x.Username).ToList(),
                    CurrentPlayer = gameLobbyManager.CurrentPlayer.Username,
                    SmallBlind = gameLobbyManager.SmallBlind.Username,
                    BigBlind = gameLobbyManager.BigBlind.Username,
                    CardsOnDeck = gameLobbyManager.CardsOnDeck,
                    Pot = gameLobbyManager.Pot,
                    CurrentBet = gameLobbyManager.CurrentBet,
                    LastAction = gameLobbyManager.LastAction,
                    CurrentGameStage = gameLobbyManager.GameState
                };

                _log.LogInformation
                    ($"The following table state is transferred to lobby [{gameLobbyId}]:\n" + 
                    gameState.ToString());

                return gameState;
            }
            return new GameState();
        }
        #endregion

    }
}
