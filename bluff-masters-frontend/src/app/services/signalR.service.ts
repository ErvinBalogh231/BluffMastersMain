import { Injectable } from '@angular/core';
import { HubConnection, HubConnectionBuilder, IHttpConnectionOptions } from '@microsoft/signalr';
import { PlayerAction } from '../models/player-action';

@Injectable({
  providedIn: 'root'
})

export class SignalRService {

  private hubConnection!: signalR.HubConnection;
  private connectionPromise?: Promise<void>;

  private buildConnection(): void {
    try {
      const options: IHttpConnectionOptions = {
        accessTokenFactory: () => localStorage.getItem('token') ?? ''
      };

      this.hubConnection = new HubConnectionBuilder()
        .withUrl('https://localhost:7153/gameHub', options)
        .withAutomaticReconnect()
        .build();
      console.log('SignalR connection built');
    } catch (err) {
      err = 'Building SignalR connection error: ' + err;
      throw err;
    }
  }

  private async startConnection(): Promise<void> {
    try {
      await this.hubConnection.start();
      console.log('SignalR connection started');
    } catch (err) {
      console.error('Starting SignalR connection failed: ', err);
      setTimeout(() => this.startConnection(), 3000); // retry
    }
  }

  async init(): Promise<void> {
    if (!this.connectionPromise) {
      this.buildConnection();
      this.connectionPromise = this.startConnection();
    }
    return this.connectionPromise;
  }

  async on<T>(eventName: string, callback: (data: T) => void): Promise<void> {
    await this.init();
    this.hubConnection.on(eventName, callback);
    console.log(`Listener attached for event: ${eventName}`);
  }

  async off(eventName: string): Promise<void> {
    await this.init();
    this.hubConnection.off(eventName);
    console.log(`Listener removed for event: ${eventName}`);
  }

  async stopConnection(): Promise<void> {
    await this.hubConnection?.stop()
      .then(() => console.log('SignalR connection stopped'))
      .catch(err => console.error('Error while stopping SignalR connection: ' + err));
  }

  async joinGameLobby(gameLobbyId: string, playerName: string): Promise<void> {
      await this.hubConnection?.invoke('JoinGameLobby', gameLobbyId, playerName)
      .then(() => console.log(`Joined to game lobby: ${gameLobbyId}`))
      .catch(err => console.error('Error while joining to game lobby: ' + err));
  }

  async leaveGameLobby(gameLobbyId: string, playerName: string): Promise<void> {
    await this.hubConnection?.invoke('LeaveGameLobby', gameLobbyId, playerName)
      .then(() => console.log(`Exiting from game lobby: ${gameLobbyId}`))
      .catch(err => console.error('Error while leaving from game lobby: ' + err));
  }

  async createGameLobby(): Promise<void> {
    await this.hubConnection?.invoke('CreateGameLobby')
      .then(() => console.log(`A new game lobby created`))
      .catch(err => console.error('Error while creating game lobby: ' + err));
  }

  async playerAction(playerAction: PlayerAction): Promise<void> {
    await this.hubConnection?.invoke('PlayerAction', playerAction)
      .then(() => console.log('Player action: ' + JSON.stringify(playerAction)))
      .catch(err => console.error('Error while sending player action: ' + err));
  }
}
