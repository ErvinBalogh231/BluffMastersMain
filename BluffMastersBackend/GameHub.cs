using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace BluffMasters
{
    public class GameHub : Hub
    {
        private static readonly ConcurrentDictionary<string, List<string>> _gameLobbies = new();
        private readonly ILogger<GameHub> _log;

        public GameHub(ILogger<GameHub> logger)
        {
            _log = logger;
        }
        
        public async Task JoinGameLobby(string gameLobbyId, string playerName)
        {
            if (string.IsNullOrEmpty(playerName)) return;

            if (_gameLobbies.TryGetValue(gameLobbyId, out var players))
            {
                _log.LogInformation($"Player [{playerName}] with connection ID [{Context.ConnectionId}] has joined to lobby [{gameLobbyId}]");
                players.Add(playerName);

                await Groups.AddToGroupAsync(Context.ConnectionId, gameLobbyId);
                await Clients.Caller.SendAsync("JoinGameLobby", gameLobbyId, players);
                await Clients.OthersInGroup(gameLobbyId).SendAsync("ReceivePlayerList", players);
            }
        }

        public async Task CreateGameLobby(string playerName)
        {
            if (string.IsNullOrEmpty(playerName)) return;

            string gameLobbyId = Guid.NewGuid().ToString();

            _gameLobbies.TryAdd(gameLobbyId, []);
            _log.LogInformation($"Game lobby [{gameLobbyId}] created");

            if (_gameLobbies.TryGetValue(gameLobbyId, out var players))
            {
                players.Add(playerName);

                await Groups.AddToGroupAsync(Context.ConnectionId, gameLobbyId);
                await Clients.Caller.SendAsync("JoinGameLobby", gameLobbyId, players);
                await Clients.Others.SendAsync("ReceiveGameLobbies", _gameLobbies.Keys.ToList());
            }
        }

        public async Task LeaveGameLobby(string gameLobbyId, string playerName)
        {
            if (_gameLobbies.TryGetValue(gameLobbyId, out var players))
            {
                players.Remove(playerName);
                _log.LogInformation($"Player [{playerName}] with connection ID [{Context.ConnectionId}] was removed from lobby [{gameLobbyId}]");

                await Groups.RemoveFromGroupAsync(Context.ConnectionId, gameLobbyId);
                await Clients.Caller.SendAsync("LeaveGameLobby", _gameLobbies.Keys.ToList());
                await Clients.OthersInGroup(gameLobbyId).SendAsync("ReceivePlayerList", players);
            }
        }

        public override async Task OnConnectedAsync()
        {
            _log.LogInformation($"Connection established with connection ID [{Context.ConnectionId}]");

            if (_gameLobbies.Keys.Any())
                await Clients.All.SendAsync("ReceiveGameLobbies", _gameLobbies.Keys.ToList());
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _log.LogInformation($"Connection lost with connection ID [{Context.ConnectionId}]");
        }
    }
}
