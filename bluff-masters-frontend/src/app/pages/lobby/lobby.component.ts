import { Component, OnInit } from '@angular/core';
import { SignalRService } from '../../services/signalR.service';
import { AuthService } from '../../services/auth-service.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-lobby',
  imports: [FormsModule, CommonModule],
  providers: [SignalRService],
  templateUrl: './lobby.component.html',
  styleUrl: './lobby.component.scss'
})

export class LobbyComponent implements OnInit {
  playerName: string = '';
  gameLobbies: string[] = [];

  gameLobbyIdInput = '';

  constructor(private signalRService: SignalRService, private authService: AuthService) { }

  async ngOnInit() {
    try {

      await this.signalRService.on<void>('ConnectionEstablished', () => {
        this.playerName = this.authService.currentUser$();
        console.log('Got connection response from server');
        console.log('Current user: ' + this.authService.currentUser$());
      });

      await this.signalRService.on<string[]>('ReceiveGameLobbies', (gameLobbies: string[]) => {
        this.gameLobbies = gameLobbies;
        console.log('Available game lobbies: ' + JSON.stringify(this.gameLobbies));
      });

    }
    catch (error) {
      console.error('Failed to set up SignalR listeners:', error);
    }

  }

  async ngOnDestroy() {
    await this.signalRService.off('ConnectionEstablished');
    await this.signalRService.off('ReceiveGameLobbies');
  }
  
  createGameLobby(): void {
    this.signalRService.createGameLobby();
  }

  joinGameLobby(): void {
    this.signalRService.joinGameLobby(this.gameLobbyIdInput, this.authService.currentUser$());
  }
}
