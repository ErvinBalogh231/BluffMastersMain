namespace BluffMasters.API.DTOs
{
    public class RoomDetails
    {
        public required string RoomId { get; set; }
        public int PlayerCount { get; set; }
        public bool IsRunning { get; set; }
        public string? HostUsername { get; set; }
        public int BigBlindBet { get; set; }
    }
}
