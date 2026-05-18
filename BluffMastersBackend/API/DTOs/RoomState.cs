using BluffMasters.Domain;
using BluffMasters.Domain.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BluffMasters.API.DTOs
{
    public class RoomState
    {
        public List<Player> PlayersInRoom { get; set; } = [];
        public string CurrentPlayer { get; set; } = "";
        public string SmallBlind { get; set; } = "";
        public string BigBlind { get; set; } = "";
        public List<Card> CardsOnDeck { get; set; } = [];
        public int Pot { get; set; }
        public int CurrentBet { get; set; }
        
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ActionType LastAction { get; set; }
        
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public GameStage CurrentGameStage { get; set; }
        
        public bool IsGameRunning { get; set; } = false;
        public int BigBlindBet { get; set; }
        public RoundResult RoundResult { get; set; } = new();

        public override string ToString()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.Never,
                Converters = { new JsonStringEnumConverter() }
            };
            
            return JsonSerializer.Serialize(this, options);
        }
    }
}
