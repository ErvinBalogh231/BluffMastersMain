using Microsoft.AspNetCore.SignalR;
using BluffMasters.Application.Services;
using BluffMasters.Domain.Entities;
using BluffMasters.Domain;
using Microsoft.AspNetCore.Authorization;

namespace BluffMasters.Infrastructure.SignalR
{
    [Authorize]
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

            if (!string.IsNullOrEmpty(Context.User?.Identity?.Name))
            {
                // Map current connection ID with username
                var username = Context.User?.Identity?.Name;
                _userConnectionService.AddConnection(username, Context.ConnectionId);
                _log.LogInformation($"Username [{username}] mapped with connection ID [{Context.ConnectionId}]");

                await Clients.Caller.SendAsync("ConnectionEstablished");
                if (_gameService.GetGameLobbies().Any())
                {
                    List<string> lobbies = _gameService.GetGameLobbies();
                    await Clients.Caller.SendAsync("ReceiveGameLobbies", _gameService.GetGameLobbies());
                }
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _log.LogInformation($"Connection lost with connection ID [{Context.ConnectionId}]");

            // First search the player based on connection Id
            string username = _userConnectionService.GetUsername(Context.ConnectionId);

            // Than find in wich lobby the player is
            string gameLobbyId = _gameService.LocatePlayersLobby(username);

            // First try removing him from the lobby
            await LeaveGameLobby(gameLobbyId, username);

            // Then unmap him from connections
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
                await Task.WhenAll(gameState.PlayersInLobby.Select(player =>
                    Clients.Client(_userConnectionService.GetConnections(player).First())
                    .SendAsync("ReceivePlayerHand", _gameService.GetPlayerHand(playerAction.GameLobbyId, player))
                    ));
            }
        }
        #endregion
    }
}
