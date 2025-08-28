import { ActionType, GameStage } from '../enums';
import { Card } from './card';

export interface GameState {
    playersInLobby: string[];
    playersPlaying: string[];
    currentPlayer: string;
    smallBlind: string;
    bigBlind: string;
    winner: string;
    cardsOnDeck: Card[];
    pot: number;
    currentBet: number;
    lastAction: ActionType;
    currentGameStage: GameStage;
    isGameRunning: boolean;
}