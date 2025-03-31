using BluffMasters.Models;
using BluffMasters.Enums;

namespace BluffMasters.Managers
{
    public class DeckManager
    {
        private List<Card> Deck;

        public DeckManager()
        {
            InitializeDeck();
        }
        public List<Card> DealCards(int numberOfCards)
        {
            List<Card> cards = new List<Card>();
            for (int i = 0; i < numberOfCards; i++)
            {
                cards.Add(Deck.First());
                Deck.RemoveAt(0);
            }
            return cards;
        }

        public void ResetDeck()
        {
            Deck.Clear();
            InitializeDeck();
        }

        private void InitializeDeck()
        {
            Deck = Enum.GetValues(typeof(Suit))
              .Cast<Suit>()
              .SelectMany(suit => Enum.GetValues(typeof(Value))
                                       .Cast<Value>()
                                       .Select(value => new Card(value, suit)))

              .ToList();

            ShuffleDeck();
        }

        private void ShuffleDeck()
        {
            //TODO: RNG improvement
            Random rng = new Random();

            //Fisher - Yates shuffle algorithm
            int n = Deck.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                Card value = Deck[k];
                Deck[k] = Deck[n];
                Deck[n] = value;
            }
        }

    }
}
