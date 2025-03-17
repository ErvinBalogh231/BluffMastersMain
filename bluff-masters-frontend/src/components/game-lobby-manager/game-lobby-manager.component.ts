import { Component, OnInit } from '@angular/core';
import { SignalrService } from '../../services/signalr.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-game-lobby-manager',
  imports: [FormsModule, CommonModule],
  providers: [SignalrService],
  templateUrl: './game-lobby-manager.component.html',
  styleUrl: './game-lobby-manager.component.scss'
})

export class GameLobbyManagerComponent implements OnInit {

  playerNameInput = '';
  gameLobbyIdInput = '';
  players: string[] = [];
  gameLobbies: string[] = [];
  gameLobbyId: string | null = null;
  playerName = '';

  constructor(private signalrService: SignalrService) {}

  ngOnInit(): void {
    this.connectSignalIr();
  }

  private connectSignalIr(): void {
    this.signalrService.startConnection().then(() => {

      this.signalrService.getHubConnection().on('LeaveGameLobby',
        (gameLobbies: string[]) => {
          this.gameLobbyId = null;
          this.players = [];
          this.gameLobbies = gameLobbies;
        });

      this.signalrService.getHubConnection().on('JoinGameLobby',
        (joinedLobbyId: string, players: string[]) => {
          this.gameLobbies = [];
          this.gameLobbyIdInput = '';
          this.gameLobbyId = joinedLobbyId;
          this.players = players;
        });

        this.signalrService.getHubConnection().on('ReceivePlayerList', 
          (players: string[]) => {
            this.players = players;
          });

      this.signalrService.getHubConnection().on('ReceiveGameLobbies',
        (gameLobbies: string[]) => {
          this.gameLobbies = gameLobbies;
        });
      
    }).catch((err) => {
      console.error('Error while starting connection: ' + err);
    });
  }

  createGameLobby(): void {
    this.playerName = this.playerNameInput;
    this.signalrService.createGameLobby(this.playerNameInput);
  }

  joinGameLobby(): void {
    if (this.gameLobbyIdInput) {
      this.playerName = this.playerNameInput;
      this.signalrService.joinGameLobby(this.gameLobbyIdInput, this.playerNameInput);
    }
  }

  leaveGameLobby(): void {
    if (this.gameLobbyId) {
      this.signalrService.leaveGameLobby(this.gameLobbyId, this.playerName);
    }
  }

}
