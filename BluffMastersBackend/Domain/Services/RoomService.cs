using BluffMasters.API.DTOs;
using BluffMasters.Domain.Entities;

namespace BluffMasters.Domain.Services
{
    public class RoomService
    {
        //TODO: change List to some thread safe data structure
        public string RoomId { get; set; } = "";
        public bool IsGameRunning { get; set; } = false;
        public List<Player> PlayersInRoom { get; set; } = [];
        // Computed property: only returns players who are currently playing
        public List<Player> PlayersPlaying => PlayersInRoom.Where(p => p.IsPlaying).ToList();
        public Player CurrentPlayer { get; set; } = new();
        public Player SmallBlind { get; set; } = new();
        public Player BigBlind { get; set; } = new();
        public Player Winner { get; set; } = new();
        public string RoomHost { get; set; } = "";
        public List<Card> WinningHand { get; set; } = [];
        public List<Card> CardsOnDeck { get; set; } = [];
        public int Pot { get; set; }
        public int CurrentBet { get; set; }
        public ActionType LastAction { get; set; }
        public GameStage GameStage { get; set; } = GameStage.PreFlop;

        private DeckManager _deckManager;

        public const int _BigBlindBet = 10;
        public RoomService()
        {
            _deckManager = new DeckManager();
        }

        public void InitializeRound()
        {
            _deckManager.ResetDeck();
            Pot = 0;

            PlayersInRoom.ForEach(player =>
            {
                player.Cards = _deckManager.DealCards(2);
                player.CurrentBet = 0;
                player.TotalBet = 0;
                player.IsActionCompleted = false;
                player.LastAction = ActionType.None;
                player.IsPlaying = true;
            });

            Random rng = new Random();
            SmallBlind = PlayersInRoom[rng.Next(PlayersInRoom.Count - 1)];
            BigBlind = GetNextPlayer(SmallBlind);
            CurrentPlayer = SmallBlind;

            // Initial betting
            SmallBlind.TotalBet = _BigBlindBet/2;
            BigBlind.TotalBet = _BigBlindBet;
            CurrentBet = _BigBlindBet;
            SmallBlind.Chips -= _BigBlindBet/2;
            BigBlind.Chips -= _BigBlindBet;

            Winner = new();
            CardsOnDeck.Clear();
            GameStage = GameStage.PreFlop;
            //TODO: Use custom RNG service instead
            
            LastAction = ActionType.None;
        }

        public void StartRoom()
        {
            IsGameRunning = true;
            InitializeRound();
        }

        public void StopRoom()
        {
            IsGameRunning = false;
            PlayersInRoom.ForEach(player =>
            {
                player.Cards.Clear();
                player.CurrentBet = 0;
                player.TotalBet = 0;
                player.IsActionCompleted = false;
                player.LastAction = ActionType.None;
                player.IsPlaying = false;
            });

            CurrentPlayer = new();
            SmallBlind = new();
            BigBlind = new();
            Winner = new();
            CardsOnDeck.Clear();
            Pot = 0;
            CurrentBet = 0;
            LastAction = ActionType.None;
            GameStage = GameStage.PreFlop;
        }

        public void PlayerAction(PlayerAction playerAction)
        {
            switch (playerAction.Action)
            {
                // If player folds he ll be removed from the active players list
                case ActionType.Fold:
                    CurrentPlayer.IsPlaying = false;
                    break;

                // Nothing happens, next players turn
                case ActionType.Check:
                    break;

                // Player's total bet become the same as the stage current bet
                // player's current bet is the difference between his total bet and the rooms's current bet
                // Same time subtracted from the player s chips
                case ActionType.Call:
                    CurrentPlayer.CurrentBet = CurrentBet - CurrentPlayer.TotalBet;
                    CurrentPlayer.TotalBet = CurrentBet;
                    CurrentPlayer.Chips -= CurrentPlayer.CurrentBet;
                    break;

                // Same, but here the players choose the bet
                // Resets the round in the current stage -> all players need to act again
                case ActionType.Raise:
                    CurrentPlayer.CurrentBet = playerAction.Bet;
                    CurrentPlayer.TotalBet += playerAction.Bet;
                    CurrentPlayer.Chips -= playerAction.Bet;
                    CurrentBet += playerAction.Bet;
                    PlayersPlaying.ForEach(player => player.IsActionCompleted = false);
                    break;

                // Bet is similar to raise but it sets the current bet to the player s bet
                // Resets the round in the current stage -> all players need to act again
                case ActionType.Bet:
                    CurrentPlayer.CurrentBet = playerAction.Bet;
                    CurrentPlayer.TotalBet = playerAction.Bet;
                    CurrentPlayer.Chips -= playerAction.Bet;
                    CurrentBet = playerAction.Bet;
                    PlayersPlaying.ForEach(player => player.IsActionCompleted = false);
                    break;
            }

            LastAction = playerAction.Action;
            CurrentPlayer.IsActionCompleted = true;
            CurrentPlayer.LastAction = playerAction.Action;

            // If all active players finished their action, move to next stage
            if (PlayersPlaying.All(p => p.IsActionCompleted))
            {
                GameStage = GetNextGameState();

                // Count the pot
                Pot += PlayersPlaying.Sum(p => p.TotalBet);
                CurrentBet = 0;
                PlayersPlaying.ForEach(player =>
                {
                    player.CurrentBet = 0;
                    player.TotalBet = 0;
                    player.LastAction = ActionType.None;
                });
                PlayersPlaying.ForEach(player => player.IsActionCompleted = false);
                CurrentPlayer = SmallBlind;

                // If all players folded or end of the round -> check winner and set to RoundEnd stage
                if (GameStage == GameStage.Showdown || PlayersPlaying.Count < 2)
                {
                    var (winner, winningHand) = HandRankingService.GetWinner(PlayersPlaying, CardsOnDeck);
                    Winner = winner;
                    WinningHand = winningHand;
                    Winner.Chips += Pot;
                    GameStage = GameStage.RoundEnd;
                    return;
                }
            }
            else
            {
                CurrentPlayer = GetNextPlayer(CurrentPlayer);
            }
        }
        
        public Player GetNextPlayer(Player currentPlayer)
        {
            if (currentPlayer == null || !PlayersPlaying.Any()) return SmallBlind;

            return PlayersPlaying[(PlayersPlaying.IndexOf(currentPlayer) + 1) % PlayersPlaying.Count];
        }

        private GameStage GetNextGameState()
        {
            switch (GameStage)
            {
                case GameStage.PreFlop:
                    CardsOnDeck.AddRange(_deckManager.DealCards(3));
                    return GameStage.Flop;

                case GameStage.Flop:
                    CardsOnDeck.AddRange(_deckManager.DealCards(1));
                    return GameStage.Turn;

                case GameStage.Turn:
                    CardsOnDeck.AddRange(_deckManager.DealCards(1));
                    return GameStage.River;

                case GameStage.River:
                    return GameStage.Showdown;

                case GameStage.Showdown:
                    return GameStage.PreFlop;

                default:
                    return GameStage.PreFlop;
            }
        }

    }
}
