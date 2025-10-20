using BluffMasters.Domain;
using BluffMasters.Domain.Entities;

namespace BluffMasters.API.DTOs
{
    public class RoomState
    {
        public List<Player> PlayersInRoom { get; set; } = [];
        public string CurrentPlayer { get; set; } = "";
        public string SmallBlind { get; set; } = "";
        public string BigBlind { get; set; } = "";
        public string Winner { get; set; } = "";
        public List<Card> WinningHand { get; set; } = [];
        public List<Card> CardsOnDeck { get; set; } = [];
        public int Pot { get; set; }
        public int CurrentBet { get; set; }
        public ActionType LastAction { get; set; }
        public GameStage CurrentGameStage { get; set; }
        public bool IsGameRunning { get; set; } = false;

        public override string ToString()
        {
            var playersInRoomList = PlayersInRoom.Count > 0
                ? $"\n\t\t{string.Join(",\n\t\t", PlayersInRoom.Select(p => $@"{{ ""Username"": ""{p.Username}"", ""Chips"": {p.Chips}, ""IsPlaying"": {p.IsPlaying.ToString().ToLower()} }}"))}\n\t"
                : "";

            var cardsOnDeckList = CardsOnDeck.Count > 0
                ? $"\n\t\t{string.Join(",\n\t\t", CardsOnDeck.Select(c => $@"""{c.Value} of {c.Suit}"""))}\n\t"
                : "";

            var winningHand = CardsOnDeck.Count > 0
                ? $"\n\t\t{string.Join(",\n\t\t", WinningHand.Select(c => $@"""{c.Value} of {c.Suit}"""))}\n\t"
                : "";

            return 
                $@"{{
	                ""PlayersInRoom"": [{playersInRoomList}],
	                ""CurrentPlayer"": ""{CurrentPlayer}"",
	                ""SmallBlind"": ""{SmallBlind}"",
	                ""BigBlind"": ""{BigBlind}"",
	                ""Winner"": ""{Winner}"",
                    ""WinningHand"": [{winningHand}],
	                ""CardsOnDeck"": [{cardsOnDeckList}],
	                ""Pot"": {Pot},
	                ""CurrentBet"": {CurrentBet},
	                ""LastAction"": ""{LastAction}"",
	                ""CurrentGameStage"": ""{CurrentGameStage}"",
	                ""IsGameRunning"": {IsGameRunning.ToString().ToLower()}
                }}";
        }
    }
}
