namespace BluffMasters.Domain.Entities
{
    public class Player
    {
        public string Username { get; set; } = "";
        public string AvatarUrl { get; set; } = "";
        public int Chips { get; set; } = 0;
        public int CurrentBet { get; set; } = 0;
        public int TotalBet { get; set; } = 0;
        public ActionType LastAction { get; set; } = ActionType.None;
        public bool IsActionCompleted { get; set; } = false;
        public bool IsPlaying { get; set; } = false;

        private List<Card> _cards = [];
        public List<Card> Cards
        {
            get { return _cards; }
            set
            {
                _cards = value.OrderBy(card => card.Value).ToList();
            }
        }

        public override string ToString()
        {
            var cardsList = Cards.Count > 0
                ? $"\n\t\t{string.Join(",\n\t\t", Cards.Select(c => $@"""{c.Value} of {c.Suit}"""))}\n\t"
                : "";

            return
                $@"{{
	                ""Username"": ""{Username}"",
	                ""AvatarUrl"": ""{AvatarUrl}"",
	                ""Chips"": {Chips},
	                ""CurrentBet"": {CurrentBet},
	                ""TotalBet"": {TotalBet},
	                ""LastAction"": ""{LastAction}"",
	                ""IsActionCompleted"": {IsActionCompleted.ToString().ToLower()},
	                ""IsPlaying"": {IsPlaying.ToString().ToLower()},
	                ""Cards"": [{cardsList}]
                }}";
        }
    }
}
