using System.Text.Json.Serialization;

namespace BluffMasters.Domain.Entities
{
    public class Card
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Suit Suit { get; }
        
        [JsonConverter(typeof(JsonStringEnumConverter))]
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
