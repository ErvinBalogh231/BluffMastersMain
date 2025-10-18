import { Component, Input } from '@angular/core';
import { SignalRService } from '../../../../services/signalR.service';
import { ActionType } from '../../../../enums';
import { PlayerAction } from '../../../../models/dto/player-action.dto';
import { RoomState } from '../../../../models/dto/game-state.dto';

@Component({
  selector: 'app-action-panel',
  imports: [],
  templateUrl: './action-panel.component.html',
  styleUrl: './action-panel.component.scss'
})
export class ActionPanelComponent {
  @Input() currentBet: number = 0
  @Input() maxRaise: number = 0; // maximum value for the raise slider (usersPlayer.chips)
  betInput: number = 0;

  constructor(private signalRService: SignalRService) { }

  sendPlayerAction(playerAction: ActionType): void {
    // ensure betInput is a number and not greater than maxRaise
    const bet = Number(this.betInput) || 0;
    const clippedBet = Math.min(bet, this.maxRaise);
    
    if (playerAction == 'Check' && this.currentBet <= this.maxRaise) {
      playerAction = this.currentBet > 0 ? 'Call' : 'Check';
    }

    const action: PlayerAction = {
      action: playerAction,
      bet: clippedBet
    };

    this.signalRService.playerAction(action);
    // reset raise input only when action was raise, otherwise keep 0
    if (playerAction === 'Raise') {
      this.betInput = 0;
    }
  }
}
