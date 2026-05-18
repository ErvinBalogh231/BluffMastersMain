namespace BluffMasters.Domain.Entities
{
    public class HandEvaluation
    {
        public Hand HandType { get; set; }
        public int Rank { get; set; }
        public List<Card> Cards { get; set; } = new();
        public List<int> DetailedRank { get; set; } = new();
    }
}
