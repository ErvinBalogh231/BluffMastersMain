import { Injectable } from '@angular/core';
import { HubConnection, HubConnectionBuilder, IHttpConnectionOptions } from '@microsoft/signalr';
import { PlayerAction } from '../models/dto/player-action.dto';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class SignalRService {

  private hubConnection!: signalR.HubConnection;
  private connectionPromise?: Promise<void>;

  private buildConnection(): void {
    try {
      const options: IHttpConnectionOptions = {
        accessTokenFactory: () => sessionStorage.getItem('token') ?? ''
      };

      this.hubConnection = new HubConnectionBuilder()
        .withUrl(environment.signalRUrl, options)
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

  async getGameRoomList(): Promise<void> {
    await this.hubConnection?.invoke('GetGameRoomList')
      .then(() => console.log('Requested game rooms from server'))
      .catch(err => console.error('Error while requesting game room list: ' + err));
  }

  async joinGameRoom(gameRoomId: string): Promise<void> {
      await this.hubConnection?.invoke('JoinGameRoom', gameRoomId)
      .then(() => console.log(`Joined to game room: ${gameRoomId}`))
      .catch(err => console.error('Error while joining to game room: ' + err));
  }

  async leaveGameRoom(): Promise<void> {
    await this.hubConnection?.invoke('LeaveGameRoom')
      .then(() => console.log(`Exited from game room`))
      .catch(err => console.error('Error while leaving from game room: ' + err));
  }

  async createGameRoom(bigBlindBet: number): Promise<void> {
    await this.hubConnection?.invoke('CreateGameRoom', bigBlindBet)
      .then(() => console.log(`A new game room created with big blind: ${bigBlindBet}`))
      .catch(err => console.error('Error while creating game room: ' + err));
  }

  async playerAction(playerAction: PlayerAction): Promise<void> {
    await this.hubConnection?.invoke('PlayerAction', playerAction)
      .then(() => console.log('Player action: ' + JSON.stringify(playerAction)))
      .catch(err => console.error('Error while sending player action: ' + err));
  }
}
