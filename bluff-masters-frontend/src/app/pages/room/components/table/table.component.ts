import { Component, Input, OnInit, OnChanges } from '@angular/core';
import { Player } from '../../../../models/player';
import { Card } from '../../../../models/card';
import { PlayerCardComponent } from '../player-card/player-card.component';
import { CardComponent } from '../card/card.component';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../../services/auth-service.service';
import { MatIconModule } from '@angular/material/icon';
import { RoundResult } from '../../../../models/round-result';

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
  @Input() currentGameStage: string = '';
  @Input() roundResult: RoundResult | null = null;

  constructor(private authService: AuthService) {}

  isWinningCard(card: Card): boolean {
    if (this.currentGameStage !== 'RoundEnd' || !this.roundResult) {
      return false;
    }
    return this.roundResult.winningCards.some(wc => wc.suit === card.suit && wc.value === card.value);
  }

  shouldAnimatePotToWinner(): boolean {
    return this.currentGameStage === 'RoundEnd' && !!this.roundResult && this.pot > 0;
  }

  getWinningHandName(): string {
    if (this.currentGameStage !== 'RoundEnd' || !this.roundResult) return '';
    
    const handNames: { [key: string]: string } = {
      'Nothing': 'High Card',
      'HighCard': 'High Card',
      'OnePair': 'One Pair',
      'TwoPair': 'Two Pair',
      'ThreeOfAKind': 'Three of a Kind',
      'Straight': 'Straight',
      'Flush': 'Flush',
      'FullHouse': 'Full House',
      'FourOfAKind': 'Four of a Kind',
      'StraightFlush': 'Straight Flush',
      'RoyalFlush': 'Royal Flush'
    };
    
    return handNames[this.roundResult.winningHand] || this.roundResult.winningHand;
  }

  getWinnerSeatClass(): string {
    if (this.currentGameStage !== 'RoundEnd' || !this.roundResult) {
      return '';
    }
    
    const arrangedPlayers = this.getArrangedPlayers();
    const winnerIndex = arrangedPlayers.findIndex(p => p.username === this.roundResult?.winnerName);
    const seatClass = `seat-${winnerIndex}`;

    if (winnerIndex === -1) return '';

    return seatClass;
  }

  getPlayerCards(player: Player): Card[] {
    // If the player is the logged-in user, get cards from mePlayerHand
    if (player.username === this.authService.currentUser$().username) {
      return this.mePlayerHand || [];
    }
    // Otherwise, get cards from player.cards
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
    
    // Filter out null values
    return arrangedPlayers.filter(p => p !== null) as Player[];
  }
}
