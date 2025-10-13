using BluffMasters.Domain;
using BluffMasters.Domain.Entities;

namespace BluffMasters.API.DTOs
{
    public class RoomState
    {
        public List<Player> PlayersInRoom { get; set; } = [];
        public List<Player> PlayersPlaying { get; set; } = [];
        public string CurrentPlayer { get; set; } = "";
        public string SmallBlind { get; set; } = "";
        public string BigBlind { get; set; } = "";
        public string Winner { get; set; } = "";
        public List<Card> CardsOnDeck { get; set; } = [];
        public int Pot { get; set; }
        public int CurrentBet { get; set; }
        public ActionType LastAction { get; set; }
        public GameStage CurrentGameStage { get; set; }
        public bool IsGameRunning { get; set; } = false;

        public override string ToString()
        {
            return $"Lobby players: {string.Join(", ", PlayersInRoom.Select(player => player))}\n" +
                   $"In game players: {string.Join(", ", PlayersPlaying.Select(player => player))}\n" +
                   $"Current Player: {CurrentPlayer}\n" +
                   $"Small Blind: {SmallBlind}\n" +
                   $"Big Blind: {BigBlind}\n" +
                   $"Cards on Deck: {string.Join(", ", CardsOnDeck)}\n" +
                   $"Pot: {Pot}\n" +
                   $"Current Bet: {CurrentBet}\n" +
                   $"Last Action: {LastAction}\n" +
                   $"Current Game State: {CurrentGameStage}\n" +
                   $"Is game running: {IsGameRunning}";
        }
    }
}
