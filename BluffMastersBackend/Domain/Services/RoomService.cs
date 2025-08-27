using BluffMasters.Domain.Entities;

namespace BluffMasters.Domain.Services
{
    public class RoomService
    {
        //TODO: change List to some thread safe data structure
        public List<Player> PlayersAtTable { get; set; } = [];
        public List<Player> PlayersPlaying { get; set; } = [];
        public Player CurrentPlayer { get; set; } = new();
        public Player SmallBlind { get; set; } = new();
        public Player BigBlind { get; set; } = new();
        public Player Winner { get; set; } = new();
        public List<Card> CardsOnDeck { get; set; } = [];
        public int Pot { get; set; }
        public int CurrentBet { get; set; }
        public ActionType LastAction { get; set; }
        public GameStage GameState { get; set; } = GameStage.PreFlop;
        public bool IsGameRunning { get; set; } = false;

        private DeckManager _deckManager;

        public RoomService()
        {
            _deckManager = new DeckManager();
        }

        public void InitializeRound()
        {
            _deckManager.ResetDeck();

            PlayersPlaying = PlayersAtTable;

            PlayersPlaying.ForEach(player =>
            {
                player.Cards = _deckManager.DealCards(2);
                player.CurrentBet = 0;
                player.TotalBet = 0;
            });

            CardsOnDeck.Clear();
            GameState = GameStage.PreFlop;
            CurrentBet = 0;
            Pot = 0;
            //TODO: Use custom RNG service instead
            Random rng = new Random();
            SmallBlind = PlayersAtTable[rng.Next(PlayersAtTable.Count - 1)];

            BigBlind = GetNextPlayer(SmallBlind);

            CurrentPlayer = SmallBlind;
        }

        public void StartGame()
        {
            IsGameRunning = true;
            InitializeRound();
        }

        public void StopGame()
        {
            IsGameRunning = false;
            PlayersPlaying.Clear();
            CardsOnDeck.Clear();
            Pot = 0;
            CurrentBet = 0;
            GameState = GameStage.PreFlop;
        }

        public void PlayerAction(PlayerAction playerAction)
        {
            switch (playerAction.Action)
            {
                // If player folds he ll be removed from the active players list
                case ActionType.Fold:
                    PlayersPlaying.Remove(CurrentPlayer);
                    break;

                // Nothing happens, next players turn
                case ActionType.Check:
                    break;

                // Players current bet become the same as the stage current bet
                // which is added to the players round total bet and to the pot too
                // same time subtracted from the player s chips
                case ActionType.Call:
                    CurrentPlayer.CurrentBet = CurrentBet;
                    CurrentPlayer.TotalBet += CurrentBet;
                    Pot += CurrentBet;
                    CurrentPlayer.Chips -= CurrentBet;
                    break;

                // same, but here the players choose the bet
                // TODO: validate that it cannot be less than the current bet
                case ActionType.Raise:
                    CurrentPlayer.CurrentBet = playerAction.Bet;
                    CurrentPlayer.TotalBet += playerAction.Bet;
                    Pot += playerAction.Bet;
                    CurrentPlayer.Chips -= playerAction.Bet;
                    CurrentBet += playerAction.Bet;
                    break;
            }

            LastAction = playerAction.Action;
            CurrentPlayer.IsActionCompleted = true;

            // if all player finished at the stage, move to next stage
            if (PlayersPlaying.All(x => x.IsActionCompleted == true))
            {
                // if all players folded or end of the round -> check winner and start a new round
                if (GameState == GameStage.Showdown || PlayersPlaying.Count < 2)
                {
                    Winner = HandRankingService.GetWinner(PlayersPlaying);
                    InitializeRound();
                    return;
                }

                GameState = GetNextGameState();
                PlayersPlaying.ForEach(player => player.IsActionCompleted = false);
                CurrentPlayer = SmallBlind;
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
            switch (GameState)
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
