import { Card } from "../models/card";
import { Suit, Value } from "../enums";

/**
   * DeckManager is used for probability calculations in LiveCoachService.
   * It is similar to the one that is implemented at the server side.
   */
export class DeckManager {
  private deck: Card[] = [];

  private readonly SUITS: Suit[] = ['CLUBS', 'DIAMONDS', 'HEARTS', 'SPADES'];
  
  private readonly VALUES: Value[] = [
    'TWO', 'THREE', 'FOUR', 'FIVE', 'SIX', 'SEVEN', 'EIGHT', 
    'NINE', 'TEN', 'JACK', 'QUEEN', 'KING', 'ACE'
  ];

  constructor() {
    this.resetDeck();
  }

  public resetDeck(): void {
    this.deck = [];
    for (const suit of this.SUITS) {
      for (const value of this.VALUES) {
        this.deck.push(new Card(suit, value));
      }
    }
  }

  // Shuffles the deck using the Fisher-Yates algorithm
  public shuffleDeck(): void {
    for (let i = this.deck.length - 1; i > 0; i--) {
      const j = Math.floor(Math.random() * (i + 1));
      [this.deck[i], this.deck[j]] = [this.deck[j], this.deck[i]];
    }
  }

  public drawCards(count: number): Card[] {
    const drawnCards: Card[] = [];
    for (let i = 0; i < count; i++) {
      const card = this.deck.pop();
      if (card) {
        drawnCards.push(card);
      }
    }
    return drawnCards;
  }

  public getRemainingCards(): Card[] {
    return this.deck;
  }

  public removeCards(cardsToRemove: Card[]): void {
    const cardsToRemoveKeys = new Set<string>();
    for (const card of cardsToRemove) {
      cardsToRemoveKeys.add(`${card.suit}-${card.value}`);
    }
    
    this.deck = this.deck.filter(card => 
      !cardsToRemoveKeys.has(`${card.suit}-${card.value}`)
    );
  }
  // Returns the cards that are not in the usedCards array
  public getComplementCards(usedCards: Card[]): Card[] {
    const usedCardKeys = new Set<string>();
    for (const card of usedCards) {
      usedCardKeys.add(`${card.suit}-${card.value}`);
    }

    const remainingCards: Card[] = [];
    for (const suit of this.SUITS) {
      for (const value of this.VALUES) {
        const cardKey = `${suit}-${value}`;
        if (!usedCardKeys.has(cardKey)) {
          remainingCards.push(new Card(suit, value));
        }
      }
    }

    return remainingCards;
  }
}