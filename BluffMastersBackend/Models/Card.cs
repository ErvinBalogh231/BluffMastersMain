using BluffMasters.Enums;

namespace BluffMasters.Models
{
    public class Card
    {
        public Suit Suit { get; }
        public Value Value { get; }

        public Card(Value value, Suit suit)
        {
            Value = value;
            Suit = suit;
        }

        public override string ToString()
        {
            return $"{Value} of {Suit}";
        }
    }

    
}
