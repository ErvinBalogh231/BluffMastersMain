using BluffMasters.Enums;

namespace BluffMasters.Models
{
    public class GameState
    {
        public List<string> PlayerList { get; set; } = [];
        public string CurrentPlayer { get; set; } = "";
        public string SmallBlind { get; set; } = "";
        public string BigBlind { get; set; } = "";
        public List<Card> CardsOnDeck { get; set; } = [];
        public int Pot { get; set; }
        public int CurrentBet { get; set; }
        public ActionType LastAction { get; set; }
        public GameStage CurrentGameStage { get; set; }

        public override string ToString()
        {
            return $"Players: {string.Join(", ", PlayerList)}\n" +
                   $"Current Player: {CurrentPlayer}\n" +
                   $"Small Blind: {SmallBlind}\n" +
                   $"Big Blind: {BigBlind}\n" +
                   $"Cards on Deck: {string.Join(", ", CardsOnDeck)}\n" +
                   $"Pot: {Pot}\n" +
                   $"Current Bet: {CurrentBet}\n" +
                   $"Last Action: {LastAction}\n" +
                   $"Current Game State: {CurrentGameStage}";
        }
    }
}
