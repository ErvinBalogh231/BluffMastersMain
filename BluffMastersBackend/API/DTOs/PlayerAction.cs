using BluffMasters.Domain;

namespace BluffMasters.API.DTOs
{
    public class PlayerAction
    {
        public ActionType Action { get; set; }
        public int Bet { get; set; }

        public override string ToString()
        {
            return 
                $"Action: {Action}\n" +
                $"Bet: {Bet}";
        }
    }
}
