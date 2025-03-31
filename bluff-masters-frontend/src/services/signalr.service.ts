import { Injectable } from '@angular/core';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { PlayerAction } from '../models/player-action';

@Injectable({
  providedIn: 'root'
})

export class SignalrService {

  private hubConnection: HubConnection;

  constructor() {
    this.hubConnection = new HubConnectionBuilder()
      .withUrl('https://localhost:7153/gameHub')
      .build();
  }

  //Components use this method to get the hub connection
  getHubConnection(): HubConnection {
    return this.hubConnection;
  }

  async startConnection(username: string): Promise<void> {
    try {
      await this.hubConnection.start();
      console.log('Connection started');
      await this.hubConnection.invoke('RegisterUser', username); // Replace 'PlayerName' with the actual player name
    } catch (err) {
      console.error('Error while starting connection: ' + err);
    }
  }

  async stopConnection(): Promise<void> {
    try {
      await this.hubConnection.stop();
      console.log('Connection stopped');
    } catch (err) {
      console.error('Error while stopping connection: ' + err);
    }
  }

  async joinGameLobby(gameLobbyId: string, playerName: string): Promise<void> {
    try {
      await this.hubConnection.invoke('JoinGameLobby', gameLobbyId, playerName);
      console.log(`Joined to game lobby: ${gameLobbyId}`);
    } catch (err) {
      console.error('Error while joining to game lobby: ' + err);
    }
  }

  async leaveGameLobby(gameLobbyId: string, playerName: string): Promise<void> {
    try {
      await this.hubConnection.invoke('LeaveGameLobby', gameLobbyId, playerName);
      console.log(`Exiting from game lobby: ${gameLobbyId}`);
    } catch (err) {
      console.error('Error while leaving from game lobby: ' + err);
    }
  }

  async createGameLobby(playerName: string): Promise<void> {
    try {
      await this.hubConnection.invoke('CreateGameLobby', playerName);
      console.log(`A new game lobby created`);
    } catch (err) {
      console.error('Error while creating game lobby: ' + err);
    }
  }

  async playerAction(playerAction: PlayerAction): Promise<void> {
    try {
      await this.hubConnection.invoke('PlayerAction', playerAction);
      console.log('Player action:' + JSON.stringify(playerAction));
    } catch (err) {
      console.error('Error while sending player action: ' + err);
    }
  }
}
