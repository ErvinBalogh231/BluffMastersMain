import { ActionType, GameStage } from '../../enums';
import { Card } from '../card';
import { Player } from '../player';

export interface RoomState {
    playersInRoom: Player[];
    playersPlaying: Player[];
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
