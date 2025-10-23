import { ActionType, GameStage } from '../../enums';
import { Card } from '../card';
import { Player } from '../player';

export interface RoomState {
  playersInRoom: Player[];
  currentPlayer: string;
  smallBlind: string;
  bigBlind: string;
  winner: string;
  winningHand: Card[];
  cardsOnDeck: Card[];
  pot: number;
  currentBet: number;
  lastAction: ActionType;
  currentGameStage: GameStage;
  isGameRunning: boolean;
  bigBlindBet: number;
}
