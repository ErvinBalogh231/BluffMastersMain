using BluffMasters.Enums;
using BluffMasters.Models;

namespace BluffMasters.Managers
{
    public class GameLobbyManager
    {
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

        private DeckManager _deckManager;

        public GameLobbyManager()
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

        public void PlayerAction(PlayerAction playerAction)
        {
            switch (playerAction.Action)
            {
                case ActionType.Fold:
                    PlayersPlaying.Remove(CurrentPlayer);
                    break;

                case ActionType.Check:
                    break;

                case ActionType.Call:
                    CurrentPlayer.CurrentBet = CurrentBet;
                    CurrentPlayer.TotalBet += CurrentBet;
                    Pot += CurrentBet;
                    CurrentPlayer.Chips -= CurrentBet;
                    break;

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
            if (PlayersPlaying.All(x => x.IsActionCompleted == true))
            {
                GameState = GetNextGameState();
                PlayersPlaying.ForEach(player => player.IsActionCompleted = false);
                CurrentPlayer = SmallBlind;
            }
            else
            {
                CurrentPlayer = GetNextPlayer(CurrentPlayer);
            }
        }

        
        private Player GetNextPlayer(Player currentPlayer)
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
                    Winner = HandRankingManager.GetWinner(PlayersPlaying);
                    return GameStage.Finished;

                case GameStage.Finished:
                    InitializeRound();
                    return GameStage.PreFlop;

                default:
                    return GameStage.PreFlop;
            }
        }
    }
}
