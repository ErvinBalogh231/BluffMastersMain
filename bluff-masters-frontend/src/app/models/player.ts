import { ActionType } from '../enums';
import { Card } from './card';

export class Player {
  username: string;
  avatarUrl: string;
  chips: number;
  currentBet: number;
  totalBet: number;
  lastAction: ActionType;
  isActionCompleted: boolean;
  isPlaying: boolean;
  cards: Card[];

  constructor() {
    this.username = '';
    this.avatarUrl = '/avatars/unknown.png';
    this.chips = 0;
    this.currentBet = 0;
    this.totalBet = 0;
    this.lastAction = 'None';
    this.isActionCompleted = false;
    this.isPlaying = false;
    this.cards = [];
  }
}
