using System.Text.Json;
using System.Text.Json.Serialization;

namespace BluffMasters.Domain.Entities
{
    public class RoundResult
    {
        public string WinnerName { get; set; } = "";
        public List<Card> WinningCards { get; set; } = new();
        
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Hand WinningHand { get; set; }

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
    }
}
