namespace BluffMasters.Domain.Entities
{
    public class Player
    {
        public string Username { get; set; } = "";
        public int Chips { get; set; } = 1000;
        public int CurrentBet { get; set; } = 0;
        public int TotalBet { get; set; } = 0;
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
    }
}
