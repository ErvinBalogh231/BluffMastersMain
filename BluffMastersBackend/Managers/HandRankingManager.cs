using BluffMasters.Models;
using BluffMasters.Enums;

namespace BluffMasters.Managers
{
    public static class HandRankingManager
    {
        public static Player GetWinner(List<Player> playerHands)
        {
            if (playerHands == null || !playerHands.Any())
                throw new ArgumentException("Player hands list cannot be null or empty.");

            // Find the player hand with the maximum hand rank
            Player winner = playerHands
                .OrderByDescending(playerHand => (int)GetHandType(playerHand.Cards))
                .First();

            return winner;
        }

        private static Hand GetHandType(List<Card> cards)
        {
            var handChecks = new Dictionary<Hand, Func<List<Card>, bool>>
            {
                { Hand.RoyalFlush, IsRoyalFlush },
                { Hand.StraightFlush, IsStraightFlush },
                { Hand.FourOfAKind, IsFourOfAKind },
                { Hand.FullHouse, IsFullHouse },
                { Hand.Flush, IsFlush },
                { Hand.Straight, IsStraight },
                { Hand.ThreeOfAKind, IsThreeOfAKind },
                { Hand.TwoPair, IsTwoPair },
                { Hand.OnePair, IsOnePair },
            };

            foreach (var handCheck in handChecks)
            {
                if (handCheck.Value(cards))
                    return handCheck.Key;
            }

            return Hand.Nothing;
        }

        private static bool IsOnePair(List<Card> cards)
        {
            return cards.GroupBy(card => card.Value)
                .Any(group => group.Count() == 2);
        }

        private static bool IsTwoPair(List<Card> cards)
        {
            return cards.GroupBy(card => card.Value)
                .Where(group => group.Count() == 2)
                .Count() == 2;
        }

        private static bool IsThreeOfAKind(List<Card> cards)
        {
            return cards.GroupBy(card => card.Value)
                .Any(group => group.Count() == 3);
        }

        private static bool IsStraight(List<Card> cards)
        {
            var sortedCards = cards.OrderBy(card => card.Value).ToList();
            for (int i = 0; i < sortedCards.Count - 1; i++)
            {
                if ((int)sortedCards[i + 1].Value - (int)sortedCards[i].Value != 1)
                    return false;
            }
            return true;
        }

        private static bool IsFlush(List<Card> cards)
        {
            return cards.GroupBy(card => card.Suit)
                .Any(group => group.Count() == 5);
        }

        private static bool IsFullHouse(List<Card> cards)
        {
            return IsThreeOfAKind(cards) && IsOnePair(cards);
        }

        private static bool IsFourOfAKind(List<Card> cards)
        {
            return cards.GroupBy(card => card.Value)
                .Any(group => group.Count() == 4);
        }

        private static bool IsStraightFlush(List<Card> cards)
        {
            return IsStraight(cards) && IsFlush(cards);
        }

        private static bool IsRoyalFlush(List<Card> cards)
        {
            return IsStraightFlush(cards) && cards.Any(card => card.Value == Value.ACE);
        }
    }
}
