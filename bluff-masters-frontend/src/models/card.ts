import { Suit, Value } from '../enums';

export class Card {
    suit: Suit;
    value: Value;

    constructor(suit: Suit, rank: Value) {
        this.suit = suit;
        this.value = rank;
    }

    toString(): string {
        return `${this.value} of ${this.suit}`;
    }
}