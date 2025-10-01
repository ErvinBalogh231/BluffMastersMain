import { Component, OnInit } from '@angular/core';
import { SignalRService } from '../../services/signalR.service';
import { AuthService } from '../../services/auth-service.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-lobby',
  imports: [FormsModule, CommonModule],
  templateUrl: './lobby.component.html',
  styleUrl: './lobby.component.scss'
})

export class LobbyComponent implements OnInit {
  playerName: string = '';
  gameRooms: string[] = [];

  roomIdInput = '';

  constructor(
    private signalRService: SignalRService,
    private authService: AuthService,
    private router: Router
  ) { }

  async ngOnInit() {
    try {
      await this.signalRService.on<string[]>('ReceiveGameRooms', (gameRooms: string[]) => {
        this.playerName = this.authService.currentUser$();
        this.gameRooms = gameRooms;
        console.log('Available game rooms (listener): ' + JSON.stringify(this.gameRooms));
      });
    }
    catch (error) {
      console.error('Failed to set up SignalR listeners:', error);
    }

    this.initLobby();
  }

  async ngOnDestroy() {
    await this.signalRService.off('ReceiveGameRooms');
  }

  initLobby(): void {
    this.playerName = this.authService.currentUser$();
    this.signalRService.getGameRooms();
  }

  createGameRoom(): void {
    this.router.navigate(['/room', 'new']);
  }

  joinGameRoom(): void {
    this.router.navigate(['/room', this.roomIdInput]);
  }
}
