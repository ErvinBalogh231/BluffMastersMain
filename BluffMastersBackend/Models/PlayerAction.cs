using BluffMasters.Enums;

namespace BluffMasters.Models
{
    public class PlayerAction
    {
        public string PlayerName { get; set; } = "";
        public string GameLobbyId { get; set; } = "";
        public ActionType Action { get; set; }
        public int Bet { get; set; }

        public override string ToString()
        {
            return $"Player: {PlayerName}\n" +
                   $"Game Lobby ID: {GameLobbyId}\n" +
                   $"Action: {Action}\n" +
                   $"Bet: {Bet}";
        }
    }
}
