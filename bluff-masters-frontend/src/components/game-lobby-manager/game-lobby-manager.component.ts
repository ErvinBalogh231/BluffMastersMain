import { Component, OnInit } from '@angular/core';
import { SignalrService } from '../../services/signalr.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { GameState } from '../../models/game-state';
import { PlayerAction } from '../../models/player-action';
import { ActionType } from '../../enums';

@Component({
  selector: 'app-game-lobby-manager',
  imports: [FormsModule, CommonModule],
  providers: [SignalrService],
  templateUrl: './game-lobby-manager.component.html',
  styleUrl: './game-lobby-manager.component.scss'
})

export class GameLobbyManagerComponent implements OnInit {

  IsSignalRConnectionEstablished: boolean = false;

  playerNameInput = '';
  gameLobbyIdInput = '';
  lobbyState: GameState | null = null;
  gameLobbyId: string | null = null;
  gameLobbies: string[] = [];
  playerName = '';

  playerAction: ActionType | null = null;
  betInput = 0;

  constructor(private signalrService: SignalrService) {}

  ngOnInit(): void {
    this.connectSignalIr();
  }

  connectSignalIr(): void {
    this.signalrService.startConnection(this.playerNameInput).then(() => {

      this.signalrService.getHubConnection().on('LeaveGameLobby',
        (gameLobbies: string[]) => {
          this.gameLobbyId = null;
          this.lobbyState = null;
          this.gameLobbies = gameLobbies;
        });

      this.signalrService.getHubConnection().on('JoinGameLobby',
        (joinedLobbyId: string, lobbyState: GameState) => {
          this.gameLobbies = [];
          this.gameLobbyIdInput = '';
          this.gameLobbyId = joinedLobbyId;
          this.lobbyState = lobbyState;

          console.log('Joined lobby: ' + this.gameLobbyId);
          console.log('Lobby state: ' + JSON.stringify(this.lobbyState));
        });

        this.signalrService.getHubConnection().on('ReceiveGameState', 
          (lobbyState: GameState) => {
            this.lobbyState = lobbyState;

            console.log('Lobby state: ' + JSON.stringify(this.lobbyState));
          });

      this.signalrService.getHubConnection().on('ReceiveGameLobbies',
        (gameLobbies: string[]) => {
          this.gameLobbies = gameLobbies;

          console.log('Available game lobbies: ' + JSON.stringify(this.gameLobbies));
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

  sendPlayerAction(playerAction: ActionType): void {
    if (this.gameLobbyId) {
      const action: PlayerAction = {
        playerName: this.playerName,
        gameLobbyId: this.gameLobbyId,
        action: playerAction,
        bet: this.betInput
      };
      this.signalrService.playerAction(action);
      this.betInput = 0;
    }
  }

}
