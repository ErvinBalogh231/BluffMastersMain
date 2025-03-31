import { ActionType } from '../enums';

export interface PlayerAction {
    playerName: string;
    gameLobbyId: string;
    action: ActionType;
    bet: number;
}