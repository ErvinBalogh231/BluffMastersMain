import { Component, Input } from '@angular/core';
import { Player } from '../../../../models/player';
import { CardComponent } from '../card/card.component';
import { MatIconModule } from "@angular/material/icon";
import { CommonModule } from '@angular/common';
import { Card } from '../../../../models/card';
import { AuthService } from '../../../../services/auth-service.service';

@Component({
  selector: 'app-player-card',
  standalone: true,
  imports: [CardComponent, MatIconModule, CommonModule],
  templateUrl: './player-card.component.html',
  styleUrl: './player-card.component.scss'
})
export class PlayerCardComponent {
  @Input() player!: Player;
  @Input() isCurrentTurn: boolean = false;
  @Input() winningHand: Card[] = [];
  @Input() currentGameStage: string = '';

  constructor(private authService: AuthService) { }

  isMainPlayer(): boolean {
    return this.authService.currentUser$().username  == this.player.username;
  }

  shouldShowCards(): boolean {
    // If not playing, don't show cards (unless it's the main player with assigned cards)
    if (!this.player.isPlaying) {
      // For main player, show cards only if they have been assigned (not null/undefined)
      if (this.isMainPlayer()) {
        return this.player.cards && this.player.cards.length > 0 && this.player.cards[0] != null;
      }
      // For other players, don't show cards
      return false;
    }
    // If playing, show cards normally
    return true;
  }

  isWinningCard(card: Card): boolean {
    if (this.currentGameStage !== 'RoundEnd' || !this.winningHand || this.winningHand.length === 0) {
      return false;
    }
    return this.winningHand.some(wc => wc.suit === card.suit && wc.value === card.value);
  }
}
