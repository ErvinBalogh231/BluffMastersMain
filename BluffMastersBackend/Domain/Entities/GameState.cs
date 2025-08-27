namespace BluffMasters.Domain.Entities
{
    public class GameState
    {
        public List<string> PlayersInLobby { get; set; } = [];
        public List<string> PlayersPlaying { get; set; } = [];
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
            return $"Lobby players: {string.Join(", ", PlayersInLobby)}\n" +
                   $"In game players: {string.Join(", ", PlayersPlaying)}\n" +
                   $"Current Player: {CurrentPlayer}\n" +
                   $"Small Blind: {SmallBlind}\n" +
                   $"Big Blind: {BigBlind}\n" +
                   $"Cards on Deck: {string.Join(", ", CardsOnDeck)}\n" +
                   $"Pot: {Pot}\n" +
                   $"Current Bet: {CurrentBet}\n" +
                   $"Last Action: {LastAction}\n" +
                   $"Current Game State: {CurrentGameStage}" +
                   $"Is game running: {IsGameRunning}";
        }
    }
}
