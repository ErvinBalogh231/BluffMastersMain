import { Card } from './card';

export class Player {
  username: string;
  chips: number;
  currentBet: number;
  totalBet: number;
  isActionCompleted: boolean;
  cards: Card[];

  constructor() {
    this.username = '';
    this.chips = 0;
    this.currentBet = 0;
    this.totalBet = 0;
    this.isActionCompleted = false;
    this.cards = [];
  }
}
