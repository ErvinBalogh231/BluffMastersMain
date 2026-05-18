using BluffMasters.Domain.Services;
using BluffMasters.Domain.Entities;
using BluffMasters.Domain;

namespace BluffMasters.Tests
{
    public class HandRankingServiceTests
    {
        [Fact]
        public void GetBestHand_WithLessThan5Cards_ShouldReturnHighCard()
        {
            // Arrange
            var cards = new List<Card>
            {
                new Card(Value.Ace, Suit.Hearts),
                new Card(Value.King, Suit.Spades),
                new Card(Value.Queen, Suit.Diamonds)
            };

            // Act
            var result = HandRankingService.GetBestHand(cards);

            // Assert
            Assert.Equal(Hand.HighCard, result.HandType);
        }

        [Fact]
        public void GetBestHand_WithPair_ShouldReturnPair()
        {
            // Arrange
            var cards = new List<Card>
            {
                new Card(Value.Ace, Suit.Hearts),
                new Card(Value.Ace, Suit.Spades),
                new Card(Value.King, Suit.Diamonds),
                new Card(Value.Queen, Suit.Clubs),
                new Card(Value.Jack, Suit.Hearts)
            };

            // Act
            var result = HandRankingService.GetBestHand(cards);

            // Assert
            Assert.Equal(Hand.Pair, result.HandType);
        }

        [Fact]
        public void GetBestHand_WithTwoPair_ShouldReturnTwoPair()
        {
            // Arrange
            var cards = new List<Card>
            {
                new Card(Value.Ace, Suit.Hearts),
                new Card(Value.Ace, Suit.Spades),
                new Card(Value.King, Suit.Diamonds),
                new Card(Value.King, Suit.Clubs),
                new Card(Value.Queen, Suit.Hearts)
            };

            // Act
            var result = HandRankingService.GetBestHand(cards);

            // Assert
            Assert.Equal(Hand.TwoPair, result.HandType);
        }

        [Fact]
        public void GetBestHand_WithThreeOfAKind_ShouldReturnThreeOfAKind()
        {
            // Arrange
            var cards = new List<Card>
            {
                new Card(Value.Ace, Suit.Hearts),
                new Card(Value.Ace, Suit.Spades),
                new Card(Value.Ace, Suit.Diamonds),
                new Card(Value.King, Suit.Clubs),
                new Card(Value.Queen, Suit.Hearts)
            };

            // Act
            var result = HandRankingService.GetBestHand(cards);

            // Assert
            Assert.Equal(Hand.ThreeOfAKind, result.HandType);
        }

        [Fact]
        public void GetBestHand_WithFlush_ShouldReturnFlush()
        {
            // Arrange
            var cards = new List<Card>
            {
                new Card(Value.Ace, Suit.Hearts),
                new Card(Value.King, Suit.Hearts),
                new Card(Value.Ten, Suit.Hearts),
                new Card(Value.Seven, Suit.Hearts),
                new Card(Value.Three, Suit.Hearts)
            };

            // Act
            var result = HandRankingService.GetBestHand(cards);

            // Assert
            Assert.Equal(Hand.Flush, result.HandType);
        }

        [Fact]
        public void GetBestHand_WithStraight_ShouldReturnStraight()
        {
            // Arrange
            var cards = new List<Card>
            {
                new Card(Value.Five, Suit.Hearts),
                new Card(Value.Four, Suit.Spades),
                new Card(Value.Three, Suit.Diamonds),
                new Card(Value.Two, Suit.Clubs),
                new Card(Value.Ace, Suit.Hearts)
            };

            // Act
            var result = HandRankingService.GetBestHand(cards);

            // Assert
            Assert.Equal(Hand.Straight, result.HandType);
        }

        [Fact]
        public void GetBestHand_WithFullHouse_ShouldReturnFullHouse()
        {
            // Arrange
            var cards = new List<Card>
            {
                new Card(Value.Ace, Suit.Hearts),
                new Card(Value.Ace, Suit.Spades),
                new Card(Value.Ace, Suit.Diamonds),
                new Card(Value.King, Suit.Clubs),
                new Card(Value.King, Suit.Hearts)
            };

            // Act
            var result = HandRankingService.GetBestHand(cards);

            // Assert
            Assert.Equal(Hand.FullHouse, result.HandType);
        }

        [Fact]
        public void GetBestHand_WithFourOfAKind_ShouldReturnFourOfAKind()
        {
            // Arrange
            var cards = new List<Card>
            {
                new Card(Value.Ace, Suit.Hearts),
                new Card(Value.Ace, Suit.Spades),
                new Card(Value.Ace, Suit.Diamonds),
                new Card(Value.Ace, Suit.Clubs),
                new Card(Value.King, Suit.Hearts)
            };

            // Act
            var result = HandRankingService.GetBestHand(cards);

            // Assert
            Assert.Equal(Hand.FourOfAKind, result.HandType);
        }

        [Fact]
        public void GetBestHand_WithStraightFlush_ShouldReturnStraightFlush()
        {
            // Arrange
            var cards = new List<Card>
            {
                new Card(Value.Nine, Suit.Hearts),
                new Card(Value.Eight, Suit.Hearts),
                new Card(Value.Seven, Suit.Hearts),
                new Card(Value.Six, Suit.Hearts),
                new Card(Value.Five, Suit.Hearts)
            };

            // Act
            var result = HandRankingService.GetBestHand(cards);

            // Assert
            Assert.Equal(Hand.StraightFlush, result.HandType);
        }

        [Fact]
        public void GetBestHand_WithRoyalFlush_ShouldReturnRoyalFlush()
        {
            // Arrange
            var cards = new List<Card>
            {
                new Card(Value.Ace, Suit.Hearts),
                new Card(Value.King, Suit.Hearts),
                new Card(Value.Queen, Suit.Hearts),
                new Card(Value.Jack, Suit.Hearts),
                new Card(Value.Ten, Suit.Hearts)
            };

            // Act
            var result = HandRankingService.GetBestHand(cards);

            // Assert
            Assert.Equal(Hand.RoyalFlush, result.HandType);
        }

        [Fact]
        public void GetRoundResult_WithSinglePlayer_ShouldReturnThatPlayer()
        {
            // Arrange
            var player = new Player 
            { 
                Username = "Player1",
                Cards = new List<Card>
                {
                    new Card(Value.Ace, Suit.Hearts),
                    new Card(Value.King, Suit.Spades)
                }
            };
            var players = new List<Player> { player };
            var communityCards = new List<Card>
            {
                new Card(Value.Queen, Suit.Diamonds),
                new Card(Value.Jack, Suit.Clubs),
                new Card(Value.Ten, Suit.Hearts)
            };

            // Act
            var result = HandRankingService.GetRoundResult(players, communityCards);

            // Assert
            Assert.Equal("Player1", result.WinnerName);
        }

        [Fact]
        public void GetRoundResult_WithMultiplePlayers_ShouldReturnPlayerWithBestHand()
        {
            // Arrange
            var player1 = new Player 
            { 
                Username = "Player1",
                Cards = new List<Card>
                {
                    new Card(Value.Ace, Suit.Hearts),
                    new Card(Value.Ace, Suit.Spades) // Pár
                }
            };
            var player2 = new Player 
            { 
                Username = "Player2",
                Cards = new List<Card>
                {
                    new Card(Value.King, Suit.Hearts),
                    new Card(Value.Queen, Suit.Spades) // Csak high card
                }
            };
            var players = new List<Player> { player1, player2 };
            var communityCards = new List<Card>
            {
                new Card(Value.Two, Suit.Diamonds),
                new Card(Value.Three, Suit.Clubs),
                new Card(Value.Four, Suit.Hearts)
            };

            // Act
            var result = HandRankingService.GetRoundResult(players, communityCards);

            // Assert
            Assert.Equal("Player1", result.WinnerName);
        }
    }
}
