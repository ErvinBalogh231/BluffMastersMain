using BluffMasters.API.DTOs;
using BluffMasters.Application.Services;
using BluffMasters.Domain;
using BluffMasters.Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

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
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _log.LogInformation($"Connection lost with connection ID [{Context.ConnectionId}]");

            // First search the player based on connection Id
            string username = _userConnectionService.GetUsername(Context.ConnectionId);

            // First try removing him from the lobby
            await LeaveGameRoom();

            // Then unmap him from connections
            if (!string.IsNullOrEmpty(username))
            {
                _userConnectionService.RemoveConnection(username, Context.ConnectionId);
                _log.LogInformation($"Connection ID [{Context.ConnectionId}] was unmapped from username [{username}]");
            }

            await base.OnDisconnectedAsync(exception);
        }

        public async Task GetGameRoomList()
        {
            if (_gameService.GetGameRoomList().Any())
                await Clients.Caller.SendAsync("ReceiveGameRoomList", _gameService.GetGameRoomList());
        }

        public async Task JoinGameRoom(string gameRoomId)
        {
            string username = _userConnectionService.GetUsername(Context.ConnectionId);
            // JoinGameRoom trigger game start if there are enough players and game is not already running
            if (await _gameService.JoinGameRoom(gameRoomId, username))
            {
                _log.LogInformation($"Player [{username}] with connection ID [{Context.ConnectionId}] has joined to room [{gameRoomId}]");

                await Groups.AddToGroupAsync(Context.ConnectionId, gameRoomId);

                RoomState roomState = _gameService.GetCurrentRoomState(gameRoomId);
                await Clients.Group(gameRoomId).SendAsync("ReceiveRoomState", roomState);

                // If game is in pre flop stage send player hands
                if (roomState.CurrentGameStage == GameStage.PreFlop && roomState.IsGameRunning)
                    await SendPlayerHands(gameRoomId);
            }
            else
                await Clients.Caller.SendAsync("InvalidRoomId");
        }

        public async Task LeaveGameRoom()
        {
            string username = _userConnectionService.GetUsername(Context.ConnectionId);
            string gameLobbyId = _gameService.LocatePlayersLobby(username);
            if (_gameService.LeaveGameRoom(gameLobbyId, username))
            {
                _log.LogInformation($"Player [{username}] with connection ID [{Context.ConnectionId}] was removed from lobby [{gameLobbyId}]");

                await Groups.RemoveFromGroupAsync(Context.ConnectionId, gameLobbyId);
                await Clients.OthersInGroup(gameLobbyId).SendAsync("ReceiveRoomState", _gameService.GetCurrentRoomState(gameLobbyId));
            }
        }

        public async Task CreateGameRoom()
        {
            string username = _userConnectionService.GetUsername(Context.ConnectionId);
            string gameRoomId = await _gameService.CreateGameRoom(username);
            if (string.IsNullOrEmpty(gameRoomId)) return;
            
            _log.LogInformation($"Game room [{gameRoomId}] created by [{username}]");

            await Groups.AddToGroupAsync(Context.ConnectionId, gameRoomId);
            // If player entered to room , send him the room Id and then the current game state
            await Clients.Caller.SendAsync("ReceiveRoomId", gameRoomId);
            await Clients.Caller.SendAsync("ReceiveRoomState", _gameService.GetCurrentRoomState(gameRoomId));
            // Notify all other users about the new game lobby
            await Clients.Others.SendAsync("ReceiveGameRoomList", _gameService.GetGameRoomList());
        }
        #endregion

        #region room management
        public async Task PlayerAction(PlayerAction playerAction)
        {
            string username = _userConnectionService.GetUsername(Context.ConnectionId);
            string roomId = _gameService.LocatePlayersLobby(username);
            _log.LogInformation($"The following player [{username}] action is received is room [{roomId}]:\n" + playerAction.ToString());

            _gameService.OnPlayerAction(roomId, playerAction);
            RoomState gameState = _gameService.GetCurrentRoomState(roomId);

            // Game state is sent to all players in the game lobby
            await Clients.Group(roomId).SendAsync("ReceiveRoomState", gameState);
        }

        private async Task SendPlayerHands(string gameRoomId)
        {
            RoomState gameState = _gameService.GetCurrentRoomState(gameRoomId);

            //Players receive only their own hand(security reasons) when the game is initialized(when game is in pre flop stage, it was initialized)
            var tasks = gameState.PlayersInRoom.Select(async player =>
            {
                var connections = _userConnectionService.GetConnections(player.Username);
                if (connections.Any())
                {
                    var playerHand = _gameService.GetPlayerHand(gameRoomId, player.Username);
                    _log.LogInformation($"Sending hand to player [{player.Username}]: {string.Join(", ", playerHand)}");

                    await Clients.Client(connections.First())
                        .SendAsync("ReceivePlayerHand", playerHand);
                }
            });

            await Task.WhenAll(tasks);

            //await Task.WhenAll(gameState.PlayersInLobby.Select(player =>
            //       Clients.Client(_userConnectionService.GetConnections(player.Username).First())
            //       .SendAsync("ReceivePlayerHand", _gameService.GetPlayerHand(gameRoomId, player.Username))
            //       ));
        }
        #endregion room management
    }
}
