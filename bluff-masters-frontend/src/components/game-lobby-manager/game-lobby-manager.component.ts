import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ActionType } from '../../app/enums';
import { GameState } from '../../app/models/game-state';
import { Card } from '../../app/models/card';
import { PlayerAction } from '../../app/models/player-action';
import { SignalRService } from '../../app/services/signalR.service';

@Component({
  selector: 'app-game-lobby-manager',
  imports: [FormsModule, CommonModule],
  providers: [SignalRService],
  templateUrl: './game-lobby-manager.component.html',
  styleUrl: './game-lobby-manager.component.scss'
})

export class GameLobbyManagerComponent implements OnInit {

  isSignalRConnectionEstablished: boolean = false;

  playerNameInput = '';
  gameLobbyIdInput = '';
  lobbyState: GameState | null = null;
  gameLobbyId: string | null = null;
  gameLobbies: string[] = [];
  playerName = '';

  playerAction: ActionType | null = null;
  betInput = 0;
  cardsInHand: Card[] = [];

  constructor(private signalRService: SignalRService) {}

  ngOnInit(): void {
    // this.connectSignalIr();
  }

  connectSignalIr(): void {

    //this.signalRService.getHubConnection().on('ConnectionEstablished',
    //  () => {
    //    this.isSignalRConnectionEstablished = true;
    //    this.playerName = this.playerNameInput;
    //    console.log('SignalR connection established');
    //  });

    //this.signalRService.getHubConnection().on('ReceiveGameLobbies',
    //  (gameLobbies: string[]) => {
    //    this.gameLobbies = gameLobbies;

    //    console.log('Available game lobbies: ' + JSON.stringify(this.gameLobbies));
    //  });

    //this.signalRService.buildConnection().then(() => {

    //  this.signalRService.getHubConnection().on('LeaveGameLobby',
    //    (gameLobbies: string[]) => {
    //      this.gameLobbyId = null;
    //      this.lobbyState = null;
    //      this.gameLobbies = gameLobbies;

    //      console.log('Left lobby: ' + this.gameLobbyId + 
    //        ' - Available lobbies: ' + JSON.stringify(this.gameLobbies));
    //    });

    //  this.signalRService.getHubConnection().on('JoinGameLobby',
    //    (joinedLobbyId: string, lobbyState: GameState) => {
    //      this.gameLobbies = [];
    //      this.gameLobbyIdInput = '';
    //      this.gameLobbyId = joinedLobbyId;
    //      this.lobbyState = lobbyState;

    //      console.log('Joined lobby: ' + this.gameLobbyId);
    //      console.log('Lobby state: ' + JSON.stringify(this.lobbyState));
    //    });

    //    this.signalRService.getHubConnection().on('ReceiveGameState', 
    //      (lobbyState: GameState) => {
    //        this.lobbyState = lobbyState;

    //        console.log('Lobby state: ' + JSON.stringify(this.lobbyState));
    //      });

      
    //  this.signalRService.getHubConnection().on('ReceivePlayerHand',
    //    (cardsInHand: Card[]) => {
    //      this.cardsInHand = cardsInHand;
    //      console.log('Cards in hand: ' + JSON.stringify(this.cardsInHand));
    //    });
      
    //}).catch((err) => {
    //  console.error('Error while starting connection: ' + err);
    //});
  }

  createGameLobby(): void {
    this.playerName = this.playerNameInput;
    this.signalRService.createGameLobby();
  }

  joinGameLobby(): void {
    if (this.gameLobbyIdInput) {
      this.playerName = this.playerNameInput;
      this.signalRService.joinGameLobby(this.gameLobbyIdInput, this.playerNameInput);
    }
  }

  leaveGameLobby(): void {
    if (this.gameLobbyId) {
      this.signalRService.leaveGameLobby(this.gameLobbyId, this.playerName);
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
      this.signalRService.playerAction(action);
      this.betInput = 0;
    }
  }

}
