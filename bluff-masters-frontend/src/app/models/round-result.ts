import { Hand } from '../enums';
import { Card } from './card';

export class RoundResult {
  winnerName: string;
  winningHand: Hand;
  winningCards: Card[];

  constructor() {
    this.winnerName = '';
    this.winningHand = 'Nothing';
    this.winningCards = [];
  }
}