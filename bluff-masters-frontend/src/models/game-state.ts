import { ActionType, GameStage } from '../enums';
import { Card } from './card';

export interface GameState {
    playerList: string[];
    currentPlayer: string;
    smallBlind: string;
    bigBlind: string;
    cardsOnDeck: Card[];
    pot: number;
    currentBet: number;
    lastAction: ActionType;
    currentGameStage: GameStage;
}