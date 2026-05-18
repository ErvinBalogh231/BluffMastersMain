using BluffMasters.Domain.Entities;
using BluffMasters.Domain.Utils;

namespace BluffMasters.Domain.Services
{
    public static class HandRankingService
    {
        public static RoundResult GetRoundResult(List<Player> players, List<Card> communityCards)
        {
            if (players == null || players.Count == 0)
                return new RoundResult();

            if (players.Count == 1)
            {
                var singlePlayerBestHand = GetBestHand(players[0].Cards.Concat(communityCards).ToList());
                
                RoundResult singlePlayerResult = new RoundResult
                {
                    WinnerName = players[0].Username,
                    WinningCards = singlePlayerBestHand.Cards,
                    WinningHand = singlePlayerBestHand.HandType
                };

                return singlePlayerResult;
            }

            var playerEvaluations = players.Select(player =>
            {
                var allCards = new List<Card>(player.Cards);
                allCards.AddRange(communityCards);
                var evaluation = GetBestHand(allCards);
                return new { Player = player, Evaluation = evaluation };
            }).ToList();

            var sortedPlayers = playerEvaluations
                .OrderByDescending(pe => pe.Evaluation.Rank)
                .ThenByDescending(pe => pe.Evaluation, new HandEvaluationComparer())
                .ToList();

            var winner = sortedPlayers.First();

            RoundResult roundResult = new RoundResult
            {
                WinnerName = winner.Player.Username,
                WinningCards = winner.Evaluation.Cards,
                WinningHand = winner.Evaluation.HandType
            };

            return roundResult;
        }

        public static HandEvaluation GetBestHand(List<Card> cards)
        {
            if (cards.Count < 5)
            {
                return new HandEvaluation
                {
                    HandType = Hand.HighCard,
                    Rank = 0,
                    Cards = cards,
                    DetailedRank = new List<int> { 0 }
                };
            }

            // There can be 6 or 7 cards from which we want to find the best 5-card hand
            var combinations = GetCombinations(cards, 5);
            HandEvaluation bestHand = new HandEvaluation
            {
                HandType = Hand.HighCard,
                Rank = 0,
                Cards = new List<Card>(),
                DetailedRank = new List<int> { 0 }
            };

            foreach (var combo in combinations)
            {
                var evaluation = EvaluateHand(combo);
                if (evaluation.Rank > bestHand.Rank)
                {
                    bestHand = evaluation;
                }
                else if (evaluation.Rank == bestHand.Rank)
                {
                    // If same rank, compare detailed ranks
                    if (HandEvaluationComparer.CompareDetailedRanks(evaluation.DetailedRank, bestHand.DetailedRank) > 0)
                    {
                        bestHand = evaluation;
                    }
                }
            }

            return bestHand;
        }

        #region Main Hand Ranking Methods
        private static HandEvaluation EvaluateHand(List<Card> cards)
        {
            var sortedCards = SortCardsByValue(cards);

            if (IsRoyalFlush(sortedCards))
                return new HandEvaluation
                {
                    HandType = Hand.RoyalFlush,
                    Rank = 10,
                    Cards = sortedCards,
                    DetailedRank = new List<int> { (int)Value.ACE }
                };

            if (IsStraightFlush(sortedCards))
                return new HandEvaluation
                {
                    HandType = Hand.StraightFlush,
                    Rank = 9,
                    Cards = sortedCards,
                    DetailedRank = GetStraightHighCard(sortedCards)
                };

            if (IsFourOfAKind(sortedCards))
                return new HandEvaluation
                {
                    HandType = Hand.FourOfAKind,
                    Rank = 8,
                    Cards = sortedCards,
                    DetailedRank = GetFourOfAKindRank(sortedCards)
                };

            if (IsFullHouse(sortedCards))
                return new HandEvaluation
                {
                    HandType = Hand.FullHouse,
                    Rank = 7,
                    Cards = sortedCards,
                    DetailedRank = GetFullHouseRank(sortedCards)
                };

            if (IsFlush(sortedCards))
                return new HandEvaluation
                {
                    HandType = Hand.Flush,
                    Rank = 6,
                    Cards = sortedCards,
                    DetailedRank = GetHighCardRanks(sortedCards)
                };

            if (IsStraight(sortedCards))
                return new HandEvaluation
                {
                    HandType = Hand.Straight,
                    Rank = 5,
                    Cards = sortedCards,
                    DetailedRank = GetStraightHighCard(sortedCards)
                };

            if (IsThreeOfAKind(sortedCards))
                return new HandEvaluation
                {
                    HandType = Hand.ThreeOfAKind,
                    Rank = 4,
                    Cards = sortedCards,
                    DetailedRank = GetThreeOfAKindRank(sortedCards)
                };

            if (IsTwoPair(sortedCards))
                return new HandEvaluation
                {
                    HandType = Hand.TwoPair,
                    Rank = 3,
                    Cards = sortedCards,
                    DetailedRank = GetTwoPairRank(sortedCards)
                };

            if (IsOnePair(sortedCards))
                return new HandEvaluation
                {
                    HandType = Hand.OnePair,
                    Rank = 2,
                    Cards = sortedCards,
                    DetailedRank = GetOnePairRank(sortedCards)
                };

            return new HandEvaluation
            {
                HandType = Hand.HighCard,
                Rank = 1,
                Cards = sortedCards,
                DetailedRank = GetHighCardRanks(sortedCards)
            };
        }

        private static bool IsRoyalFlush(List<Card> cards)
        {
            if (!IsFlush(cards) || !IsStraight(cards)) return false;
            var values = cards.Select(c => c.Value).ToList();
            return values.Contains(Value.ACE) && values.Contains(Value.KING);
        }

        private static bool IsStraightFlush(List<Card> cards)
        {
            return IsFlush(cards) && IsStraight(cards);
        }

        private static bool IsFourOfAKind(List<Card> cards)
        {
            var valueCounts = GetValueCounts(cards);
            return valueCounts.Values.Any(count => count == 4);
        }

        private static bool IsFullHouse(List<Card> cards)
        {
            var valueCounts = GetValueCounts(cards);
            var counts = valueCounts.Values.OrderByDescending(c => c).ToList();
            return counts.Count >= 2 && counts[0] == 3 && counts[1] == 2;
        }

        private static bool IsFlush(List<Card> cards)
        {
            var suit = cards[0].Suit;
            return cards.All(card => card.Suit == suit);
        }

        private static bool IsStraight(List<Card> cards)
        {
            var values = cards.Select(c => (int)c.Value).OrderBy(v => v).ToList();

            // Normal straight check
            bool isSequential = true;
            for (int i = 0; i < values.Count - 1; i++)
            {
                if (values[i + 1] != values[i] + 1)
                {
                    isSequential = false;
                    break;
                }
            }

            if (isSequential) return true;

            // Special case: A-2-3-4-5 (wheel)
            return values[0] == (int)Value.TWO && 
                   values[1] == (int)Value.THREE && 
                   values[2] == (int)Value.FOUR &&
                   values[3] == (int)Value.FIVE && 
                   values[4] == (int)Value.ACE;
        }

        private static bool IsThreeOfAKind(List<Card> cards)
        {
            var valueCounts = GetValueCounts(cards);
            return valueCounts.Values.Any(count => count == 3);
        }

        private static bool IsTwoPair(List<Card> cards)
        {
            var valueCounts = GetValueCounts(cards);
            var pairs = valueCounts.Values.Where(count => count == 2).ToList();
            return pairs.Count == 2;
        }

        private static bool IsOnePair(List<Card> cards)
        {
            var valueCounts = GetValueCounts(cards);
            return valueCounts.Values.Any(count => count == 2);
        }
        #endregion Main Hand Ranking Methods

        #region Tie Breaking Methods
        private static List<int> GetStraightHighCard(List<Card> cards)
        {
            var values = cards.Select(c => (int)c.Value).OrderByDescending(v => v).ToList();
            // Check for wheel (A-2-3-4-5)
            if (values[0] == (int)Value.ACE && values[4] == (int)Value.TWO)
            {
                return new List<int> { (int)Value.FIVE }; // 5-high straight
            }
            return new List<int> { values[0] }; // Highest card
        }

        private static List<int> GetFourOfAKindRank(List<Card> cards)
        {
            var valueCounts = GetValueCounts(cards);
            int quadValue = 0;
            int kicker = 0;

            foreach (var kvp in valueCounts)
            {
                if (kvp.Value == 4)
                    quadValue = (int)kvp.Key;
                else
                    kicker = (int)kvp.Key;
            }

            return new List<int> { quadValue, kicker };
        }

        private static List<int> GetFullHouseRank(List<Card> cards)
        {
            var valueCounts = GetValueCounts(cards);
            int threeValue = 0;
            int pairValue = 0;

            foreach (var kvp in valueCounts)
            {
                if (kvp.Value == 3)
                    threeValue = (int)kvp.Key;
                else if (kvp.Value == 2)
                    pairValue = (int)kvp.Key;
            }

            return new List<int> { threeValue, pairValue };
        }

        private static List<int> GetThreeOfAKindRank(List<Card> cards)
        {
            var valueCounts = GetValueCounts(cards);
            int threeValue = 0;
            var kickers = new List<int>();

            foreach (var kvp in valueCounts)
            {
                if (kvp.Value == 3)
                    threeValue = (int)kvp.Key;
                else
                    kickers.Add((int)kvp.Key);
            }

            kickers.Sort((a, b) => b.CompareTo(a)); // Sort descending
            var result = new List<int> { threeValue };
            result.AddRange(kickers);
            return result;
        }

        private static List<int> GetTwoPairRank(List<Card> cards)
        {
            var valueCounts = GetValueCounts(cards);
            var pairs = new List<int>();
            int kicker = 0;

            foreach (var kvp in valueCounts)
            {
                if (kvp.Value == 2)
                    pairs.Add((int)kvp.Key);
                else
                    kicker = (int)kvp.Key;
            }

            pairs.Sort((a, b) => b.CompareTo(a)); // Sort descending
            pairs.Add(kicker);
            return pairs;
        }

        private static List<int> GetOnePairRank(List<Card> cards)
        {
            var valueCounts = GetValueCounts(cards);
            int pairValue = 0;
            var kickers = new List<int>();

            foreach (var kvp in valueCounts)
            {
                if (kvp.Value == 2)
                    pairValue = (int)kvp.Key;
                else
                    kickers.Add((int)kvp.Key);
            }

            kickers.Sort((a, b) => b.CompareTo(a)); // Sort descending
            var result = new List<int> { pairValue };
            result.AddRange(kickers);
            return result;
        }

        private static List<int> GetHighCardRanks(List<Card> cards)
        {
            return cards.Select(c => (int)c.Value).ToList();
        }
        #endregion Tie Breaking Detailed Rank Calculations

        #region Utility Methods
        private static Dictionary<Value, int> GetValueCounts(List<Card> cards)
        {
            var counts = new Dictionary<Value, int>();
            foreach (var card in cards)
            {
                if (counts.ContainsKey(card.Value))
                    counts[card.Value]++;
                else
                    counts[card.Value] = 1;
            }
            return counts;
        }

        private static List<Card> SortCardsByValue(List<Card> cards)
        {
            return cards.OrderByDescending(c => (int)c.Value).ToList();
        }

        private static List<List<Card>> GetCombinations(List<Card> cards, int size)
        {
            if (size > cards.Count) return new List<List<Card>>();
            if (size == cards.Count) return new List<List<Card>> { cards };
            if (size == 1) return cards.Select(card => new List<Card> { card }).ToList();

            var combos = new List<List<Card>>();
            for (int i = 0; i < cards.Count - size + 1; i++)
            {
                var head = cards[i];
                var tailCombos = GetCombinations(cards.Skip(i + 1).ToList(), size - 1);
                foreach (var tail in tailCombos)
                {
                    var combo = new List<Card> { head };
                    combo.AddRange(tail);
                    combos.Add(combo);
                }
            }
            return combos;
        }
        #endregion Utility Methods
        
    }
}
