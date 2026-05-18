using Moq;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using BluffMasters.Application.Services;
using BluffMasters.Application.Models;
using BluffMasters.Infrastructure.Persistance.Repositories;

namespace BluffMasters.Tests
{
    public class GameServiceTests
    {
        private readonly Mock<ILogger<GameService>> _mockLogger;
        private readonly Mock<IServiceProvider> _mockServiceProvider;
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<IServiceScope> _mockScope;
        private readonly GameService _gameService;

        public GameServiceTests()
        {
            _mockLogger = new Mock<ILogger<GameService>>();
            _mockServiceProvider = new Mock<IServiceProvider>();
            _mockUserRepository = new Mock<IUserRepository>();
            _mockScope = new Mock<IServiceScope>();

            // Setup service provider mock
            var mockScopeFactory = new Mock<IServiceScopeFactory>();
            mockScopeFactory.Setup(x => x.CreateScope()).Returns(_mockScope.Object);
            _mockScope.Setup(x => x.ServiceProvider.GetService(typeof(IUserRepository)))
                .Returns(_mockUserRepository.Object);

            _mockServiceProvider.Setup(x => x.CreateScope()).Returns(_mockScope.Object);
            _mockScope.Setup(x => x.ServiceProvider.GetRequiredService<IUserRepository>())
                .Returns(_mockUserRepository.Object);

            _gameService = new GameService(_mockLogger.Object, _mockServiceProvider.Object);
        }

        [Fact]
        public async Task CreateGameRoom_WithValidPlayerName_ShouldReturnRoomId()
        {
            // Arrange
            string playerName = "TestPlayer";
            int bigBlind = 10;
            var mockUser = new User 
            { 
                Username = playerName,
                AccountBalance = 1000,
                AvatarUrl = "/avatars/test.png"
            };

            _mockUserRepository.Setup(x => x.GetByUsernameAsync(playerName))
                .ReturnsAsync(mockUser);

            // Act
            string roomId = await _gameService.CreateGameRoom(playerName, bigBlind);

            // Assert
            Assert.NotEmpty(roomId);
            Assert.NotEqual(string.Empty, roomId);
        }

        [Fact]
        public async Task CreateGameRoom_WithEmptyPlayerName_ShouldReturnEmptyString()
        {
            // Arrange
            string playerName = "";
            int bigBlind = 10;

            // Act
            string roomId = await _gameService.CreateGameRoom(playerName, bigBlind);

            // Assert
            Assert.Empty(roomId);
        }

        [Fact]
        public async Task CreateGameRoom_WithNullPlayerName_ShouldReturnEmptyString()
        {
            // Arrange
            string? playerName = null;
            int bigBlind = 10;

            // Act
            string roomId = await _gameService.CreateGameRoom(playerName!, bigBlind);

            // Assert
            Assert.Empty(roomId);
        }

        [Fact]
        public async Task JoinGameRoom_WithValidRoomIdAndPlayer_ShouldReturnTrue()
        {
            // Arrange
            string playerName = "TestPlayer";
            string player2Name = "TestPlayer2";
            int bigBlind = 10;
            
            var mockUser1 = new User 
            { 
                Username = playerName,
                AccountBalance = 1000,
                AvatarUrl = "/avatars/test.png"
            };
            
            var mockUser2 = new User 
            { 
                Username = player2Name,
                AccountBalance = 1000,
                AvatarUrl = "/avatars/test2.png"
            };

            _mockUserRepository.Setup(x => x.GetByUsernameAsync(playerName))
                .ReturnsAsync(mockUser1);
            _mockUserRepository.Setup(x => x.GetByUsernameAsync(player2Name))
                .ReturnsAsync(mockUser2);

            string roomId = await _gameService.CreateGameRoom(playerName, bigBlind);

            // Act
            bool result = await _gameService.JoinGameRoom(roomId, player2Name);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task JoinGameRoom_WithEmptyRoomId_ShouldReturnFalse()
        {
            // Arrange
            string roomId = "";
            string playerName = "TestPlayer";

            // Act
            bool result = await _gameService.JoinGameRoom(roomId, playerName);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task JoinGameRoom_WithEmptyPlayerName_ShouldReturnFalse()
        {
            // Arrange
            string roomId = "validRoomId";
            string playerName = "";

            // Act
            bool result = await _gameService.JoinGameRoom(roomId, playerName);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task JoinGameRoom_WithInvalidRoomId_ShouldReturnFalse()
        {
            // Arrange
            string invalidRoomId = "invalidRoomId";
            string playerName = "TestPlayer";
            
            var mockUser = new User 
            { 
                Username = playerName,
                AccountBalance = 1000,
                AvatarUrl = "/avatars/test.png"
            };

            _mockUserRepository.Setup(x => x.GetByUsernameAsync(playerName))
                .ReturnsAsync(mockUser);

            // Act
            bool result = await _gameService.JoinGameRoom(invalidRoomId, playerName);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void GetGameRoomList_InitiallyEmpty_ShouldReturnEmptyList()
        {
            // Arrange & Act
            var gameService = new GameService(_mockLogger.Object, _mockServiceProvider.Object);
            var roomList = gameService.GetGameRoomList();

            // Assert
            Assert.Empty(roomList);
        }

        [Fact]
        public async Task GetGameRoomList_WithCreatedRoom_ShouldReturnOneRoom()
        {
            // Arrange
            string playerName = "TestPlayer";
            int bigBlind = 10;
            
            var mockUser = new User 
            { 
                Username = playerName,
                AccountBalance = 1000,
                AvatarUrl = "/avatars/test.png"
            };

            _mockUserRepository.Setup(x => x.GetByUsernameAsync(playerName))
                .ReturnsAsync(mockUser);

            await _gameService.CreateGameRoom(playerName, bigBlind);

            // Act
            var roomList = _gameService.GetGameRoomList();

            // Assert
            Assert.Single(roomList);
            Assert.Equal(playerName, roomList[0].HostUsername);
            Assert.Equal(bigBlind, roomList[0].BigBlindBet);
        }

        [Fact]
        public async Task LocatePlayersLobby_WithPlayerInRoom_ShouldReturnRoomId()
        {
            // Arrange
            string playerName = "TestPlayer";
            int bigBlind = 10;
            
            var mockUser = new User 
            { 
                Username = playerName,
                AccountBalance = 1000,
                AvatarUrl = "/avatars/test.png"
            };

            _mockUserRepository.Setup(x => x.GetByUsernameAsync(playerName))
                .ReturnsAsync(mockUser);

            string roomId = await _gameService.CreateGameRoom(playerName, bigBlind);

            // Act
            string foundRoomId = _gameService.LocatePlayersLobby(playerName);

            // Assert
            Assert.Equal(roomId, foundRoomId);
        }

        [Fact]
        public void LocatePlayersLobby_WithPlayerNotInAnyRoom_ShouldReturnEmptyString()
        {
            // Arrange
            string playerName = "NonExistentPlayer";

            // Act
            string foundRoomId = _gameService.LocatePlayersLobby(playerName);

            // Assert
            Assert.Empty(foundRoomId);
        }
    }
}
