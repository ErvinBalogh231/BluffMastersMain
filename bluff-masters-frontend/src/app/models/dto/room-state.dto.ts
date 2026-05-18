import { ActionType, GameStage } from '../../enums';
import { Card } from '../card';
import { Player } from '../player';
import { RoundResult } from '../round-result';

export interface RoomState {
  playersInRoom: Player[];
  currentPlayer: string;
  smallBlind: string;
  bigBlind: string;
  cardsOnDeck: Card[];
  pot: number;
  currentBet: number;
  lastAction: ActionType;
  currentGameStage: GameStage;
  isGameRunning: boolean;
  bigBlindBet: number;
  roundResult: RoundResult;
}
