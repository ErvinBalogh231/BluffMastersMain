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

  constructor(private authService: AuthService) { }

  isMainPlayer(): boolean {
    return this.authService.currentUser$().username  == this.player.username;
  }
}
