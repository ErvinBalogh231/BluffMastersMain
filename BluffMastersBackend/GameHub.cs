using BluffMasters.Services;
using Microsoft.AspNetCore.SignalR;
using BluffMasters.Enums;
using BluffMasters.Models;
using System.Collections.Concurrent;

namespace BluffMasters
{
    public class GameHub : Hub
    {
        private UserConnectionService _userConnectionService;
        private GameService _gameService;
        private readonly ILogger<GameHub> _log;

        public GameHub(UserConnectionService userConnectionService, GameService gameService, ILogger<GameHub> logger)
        {
            _userConnectionService = userConnectionService;
            _gameService = gameService;
            _log = logger;
        }

        #region game lobby management
        public override async Task OnConnectedAsync()
        {
            _log.LogInformation($"Connection established with connection ID [{Context.ConnectionId}]");

            await base.OnConnectedAsync();

            if (_gameService.GetGameLobbies().Any())
                await Clients.Caller.SendAsync("ReceiveGameLobbies", _gameService.GetGameLobbies());
        }

        public void RegisterUser(string username)
        {
            if (!string.IsNullOrEmpty(username))
            {
                _userConnectionService.AddConnection(username, Context.ConnectionId);
                _log.LogInformation($"Username [{username}] mapped with connection ID [{Context.ConnectionId}]");
            }
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _log.LogInformation($"Connection lost with connection ID [{Context.ConnectionId}]");

            string username = _userConnectionService.GetUsername(Context.ConnectionId);

            if (!string.IsNullOrEmpty(username))
            {
                _userConnectionService.RemoveConnection(username, Context.ConnectionId);
                _log.LogInformation($"Connection ID [{Context.ConnectionId}] was unmapped from username [{username}]");
            }

            await base.OnDisconnectedAsync(exception);
        }

        public async Task JoinGameLobby(string gameLobbyId, string username)
        {
            if (_gameService.JoinGameLobby(gameLobbyId, username))
            {
                _log.LogInformation($"Player [{username}] with connection ID [{Context.ConnectionId}] has joined to lobby [{gameLobbyId}]");
                
                await Groups.AddToGroupAsync(Context.ConnectionId, gameLobbyId);
                await Clients.Caller.SendAsync("JoinGameLobby", gameLobbyId, _gameService.GetCurrentGameState(gameLobbyId));
                await Clients.OthersInGroup(gameLobbyId).SendAsync("ReceiveGameState", _gameService.GetCurrentGameState(gameLobbyId));
            }
        }

        public async Task LeaveGameLobby(string gameLobbyId, string username)
        {
            if (_gameService.LeaveGameLobby(gameLobbyId, username))
            {
                _log.LogInformation($"Player [{username}] with connection ID [{Context.ConnectionId}] was removed from lobby [{gameLobbyId}]");

                await Groups.RemoveFromGroupAsync(Context.ConnectionId, gameLobbyId);
                await Clients.Caller.SendAsync("LeaveGameLobby", _gameService.GetGameLobbies());
                await Clients.OthersInGroup(gameLobbyId).SendAsync("ReceiveGameState", _gameService.GetCurrentGameState(gameLobbyId));
            }
        }

        public async Task CreateGameLobby(string username)
        {
            string gameLobbyId = _gameService.CreateGameLobby(username);
            if (string.IsNullOrEmpty(gameLobbyId)) return;
            
            _log.LogInformation($"Game lobby [{gameLobbyId}] created");

            await Groups.AddToGroupAsync(Context.ConnectionId, gameLobbyId);
            await Clients.Caller.SendAsync("JoinGameLobby", gameLobbyId, _gameService.GetCurrentGameState(gameLobbyId));
            await Clients.Others.SendAsync("ReceiveGameLobbies", _gameService.GetGameLobbies());
        }
        #endregion

        #region game management
        public async Task PlayerAction(PlayerAction playerAction)
        {
            _log.LogInformation
                    ($"The following player action is received:\n" +
                    playerAction.ToString());

            _gameService.OnPlayerAction(playerAction);
            GameState gameState = _gameService.GetCurrentGameState(playerAction.GameLobbyId);

            // Game state is sent to all players in the game lobby
            await Clients.Group(playerAction.GameLobbyId).SendAsync("ReceiveGameState", gameState);

            // But players receive only their own hand (security reasons) when the game is initialized (when game is in pre flop stage, it was initialized)
            if (gameState.CurrentGameStage == GameStage.PreFlop)
            {
                foreach (string player in gameState.PlayerList)
                {
                    await Task.WhenAll(gameState.PlayerList.Select(player =>
                        Clients.Group(playerAction.GameLobbyId)
                        .SendAsync("ReceivePlayerHand", player, _gameService.GetPlayerHand(playerAction.GameLobbyId, player))));
                }
            }
        }


        #endregion
    }
}
