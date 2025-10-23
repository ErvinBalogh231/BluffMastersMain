import { Component, Input, OnInit, OnChanges } from '@angular/core';
import { Player } from '../../../../models/player';
import { Card } from '../../../../models/card';
import { PlayerCardComponent } from '../player-card/player-card.component';
import { CardComponent } from '../card/card.component';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../../services/auth-service.service';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-table',
  standalone: true,
  imports: [PlayerCardComponent, CardComponent, CommonModule, MatIconModule],
  templateUrl: './table.component.html',
  styleUrl: './table.component.scss'
})
export class TableComponent {
  @Input() players: Player[] = [];
  @Input() mePlayerHand?: Card[] = [];
  @Input() mePlayerName: string = '';
  @Input() communityCards: Card[] = [];
  @Input() pot: number = 0;
  @Input() currentPlayer: string = '';

  constructor(private authService: AuthService) {}

  getPlayerCards(player: Player): Card[] {
    // Ha a játékos a bejelentkezett felhasználó, akkor mePlayerHand-ből veszi a kártyákat
    if (player.username === this.authService.currentUser$().username) {
      return this.mePlayerHand || [];
    }
    // Különben a player.cards-ból
    return player.cards || [];
  }

  getPlayerWithCards(player: Player): Player {
    const playerWithCards = {
      ...player,
      cards: this.getPlayerCards(player)
    };
    return playerWithCards;
  }

  getArrangedPlayers(): Player[] {
    if (!this.players || this.players.length === 0) {
      return [];
    }

    const currentUser = this.authService.currentUser$().username;
    const currentPlayerIndex = this.players.findIndex(p => p.username === currentUser);
    
    if (currentPlayerIndex === -1) {
      return this.players;
    }

    const arrangedPlayers: (Player | null)[] = new Array(7).fill(null);
    
    arrangedPlayers[0] = this.players[currentPlayerIndex];
    
    let seatIndex = 0;
    for (let i = 0; i < this.players.length; i++) {
      if (i === currentPlayerIndex) continue; // Skip the current player
      
      // Skip seat 3 (reserved for current player)
      if (seatIndex === 0) seatIndex++;
      
      if (seatIndex < 7) {
        arrangedPlayers[seatIndex] = this.players[i];
        seatIndex++;
      }
    }
    
    // Kiszűrjük a null értékeket
    return arrangedPlayers.filter(p => p !== null) as Player[];
  }
}
