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
            return 
                $"Username: {Username}\n" +
                $"Avatar URL: {AvatarUrl}\n" +
                $"Chips: {Chips}\n" +
                $"Current Bet: {CurrentBet}\n" +
                $"Total Bet: {TotalBet}\n" +
                $"Last Action: {LastAction}\n" +
                $"Action Completed: {IsActionCompleted}\n" +
                $"Cards: {string.Join(", ", Cards)}";
        }
    }
}
