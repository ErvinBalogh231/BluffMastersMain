import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Card } from '../../../../models/card';
import { Suit, Value } from '../../../../enums';

@Component({
  selector: 'app-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './card.component.html',
  styleUrl: './card.component.scss'
})
export class CardComponent implements OnChanges {
  @Input() card?: Card;
  @Input() isWinningCard: boolean = false;
  faceUp: boolean = false;

  suitSymbols: Record<Suit, string> = {
    CLUBS: '♣',
    DIAMONDS: '♦',
    HEARTS: '♥',
    SPADES: '♠'
  };

  valueSymbols: Record<Value, string> = {
    TWO: '2',
    THREE: '3',
    FOUR: '4',
    FIVE: '5',
    SIX: '6',
    SEVEN: '7',
    EIGHT: '8',
    NINE: '9',
    TEN: '10',
    JACK: 'J',
    QUEEN: 'Q',
    KING: 'K',
    ACE: 'A'
  };

  // If the card input changes, update faceUp state with animation
  ngOnChanges(changes: SimpleChanges) {
    if (changes['card']) {
      const previousCard = changes['card'].previousValue;
      const currentCard = changes['card'].currentValue;
      
      if (currentCard && !previousCard) {
        // Card gets value for the first time - play flip animation
        this.faceUp = false;
        setTimeout(() => {
          this.faceUp = true;
        }, 100);
      } else if (!currentCard && previousCard) {
        // Card value is removed - flip back to face down
        this.faceUp = false;
      } else if (currentCard && previousCard) {
        // Card value changed (already had a value) - stay face up
        this.faceUp = true;
      }
    }
  }

  get suitSymbol(): string {
    return this.card ? this.suitSymbols[this.card.suit] : '';
  }

  get valueSymbol(): string {
    return this.card ? this.valueSymbols[this.card.value] : '';
  }

  getSuitColorClass(): string {
    if (!this.card) return '';
    
    // If the card is Diamonds or Hearts, return 'red-suit', else 'black-suit'
    return (this.card.suit === 'DIAMONDS' || this.card.suit === 'HEARTS') ? 'red-suit' : 'black-suit';
  }
}
