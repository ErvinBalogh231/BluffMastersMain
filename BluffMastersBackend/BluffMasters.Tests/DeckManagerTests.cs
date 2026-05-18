using BluffMasters.Domain.Services;
using BluffMasters.Domain.Entities;
using BluffMasters.Domain;

namespace BluffMasters.Tests
{
    public class DeckManagerTests
    {
        [Fact]
        public void DeckManager_ShouldInitializeWith52Cards()
        {
            // Arrange & Act
            var deckManager = new DeckManager();

            // Assert
            var dealtCards = deckManager.DealCards(52);
            Assert.Equal(52, dealtCards.Count);
        }

        [Fact]
        public void DealCards_ShouldReturnRequestedNumberOfCards()
        {
            // Arrange
            var deckManager = new DeckManager();
            int requestedCards = 5;

            // Act
            var cards = deckManager.DealCards(requestedCards);

            // Assert
            Assert.Equal(requestedCards, cards.Count);
        }

        [Fact]
        public void DealCards_ShouldNotReturnDuplicateCards()
        {
            // Arrange
            var deckManager = new DeckManager();

            // Act
            var cards = deckManager.DealCards(10);

            // Assert
            var uniqueCards = cards.Distinct().Count();
            Assert.Equal(10, uniqueCards);
        }

        [Fact]
        public void ResetDeck_ShouldAllowDealingAnotherFullDeck()
        {
            // Arrange
            var deckManager = new DeckManager();
            deckManager.DealCards(52); // Osztunk 52 kártyát

            // Act
            deckManager.ResetDeck(); // Reset
            var newCards = deckManager.DealCards(52);

            // Assert
            Assert.Equal(52, newCards.Count);
        }

        [Fact]
        public void DealCards_ShouldContainAllSuits()
        {
            // Arrange
            var deckManager = new DeckManager();

            // Act
            var cards = deckManager.DealCards(52);

            // Assert
            Assert.Contains(cards, c => c.Suit == Suit.Hearts);
            Assert.Contains(cards, c => c.Suit == Suit.Diamonds);
            Assert.Contains(cards, c => c.Suit == Suit.Clubs);
            Assert.Contains(cards, c => c.Suit == Suit.Spades);
        }

        [Fact]
        public void DealCards_ShouldContainAllValues()
        {
            // Arrange
            var deckManager = new DeckManager();

            // Act
            var cards = deckManager.DealCards(52);

            // Assert
            Assert.Contains(cards, c => c.Value == Value.Ace);
            Assert.Contains(cards, c => c.Value == Value.King);
            Assert.Contains(cards, c => c.Value == Value.Queen);
            Assert.Contains(cards, c => c.Value == Value.Jack);
            Assert.Contains(cards, c => c.Value == Value.Ten);
            Assert.Contains(cards, c => c.Value == Value.Two);
        }
    }
}
