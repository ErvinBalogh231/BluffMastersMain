import { Component, Input, OnInit } from '@angular/core';
import { SignalRService } from '../../../../services/signalR.service';
import { ActionType, GameStage } from '../../../../enums';
import { PlayerAction } from '../../../../models/dto/player-action.dto';

@Component({
  selector: 'app-action-panel',
  imports: [],
  templateUrl: './action-panel.component.html',
  styleUrl: './action-panel.component.scss'
})
export class ActionPanelComponent implements OnInit {
  @Input() currentBet: number = 0;
  @Input() bigBlindBet: number = 0;
  @Input() maxRaise: number = 0; // maximum value for the raise slider (usersPlayer.chips)
  @Input() mePlayerTotalBet: number = 0; // player's total bet in current round
  @Input() roomStateCurrentBet: number = 0; // room's current bet
  betInput: number = 0;

  constructor(private signalRService: SignalRService) { }

  ngOnInit(): void {
    // Set initial betInput to bigBlindBet or currentBet (whichever is higher)
    this.betInput = Math.max(this.bigBlindBet, this.currentBet);
  }

  get minBet(): number {
    return this.currentBet;
  }

  get checkOrCall(): string {
    return this.currentBet > this.mePlayerTotalBet ? 'Call' : 'Check';
  }

  get raiseOrBet(): string {
    return this.roomStateCurrentBet > 0 ? 'Raise' : 'Bet';
  }

  onSliderChange(event: Event): void {
    const target = event.target as HTMLInputElement;
    const value = Number(target.value);
    
    // Set betInput to the slider value
    this.betInput = value;
    
    // Ensure it's at least minBet
    if (this.betInput < this.minBet) {
      this.betInput = this.minBet;
      target.value = String(this.betInput);
    }
  }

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
