using System.Text.Json;
using System.Text.Json.Serialization;

namespace BluffMasters.Domain.Entities
{
    public class Player
    {
        public string Username { get; set; } = "";
        public string AvatarUrl { get; set; } = "";
        public int Chips { get; set; } = 0;
        public int TotalBet { get; set; } = 0;
        public int CurrentBet { get; set; } = 0;
        
        [JsonConverter(typeof(JsonStringEnumConverter))]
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
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Converters = { new JsonStringEnumConverter() }
            };
            
            return JsonSerializer.Serialize(this, options);
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Player other = (Player)obj;
            return Username == other.Username;
        }

        public override int GetHashCode()
        {
            return Username?.GetHashCode() ?? 0;
        }

        public static bool operator ==(Player? left, Player? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left.Equals(right);
        }

        public static bool operator !=(Player? left, Player? right)
        {
            return !(left == right);
        }
    }
}
