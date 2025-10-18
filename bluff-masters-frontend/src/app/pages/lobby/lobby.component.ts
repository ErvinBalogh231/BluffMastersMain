import { Component, OnInit } from '@angular/core';
import { SignalRService } from '../../services/signalR.service';
import { AuthService } from '../../services/auth-service.service';
import { FormsModule } from '@angular/forms';
import { RoomDetails } from '../../models/dto/room-details.dto';
import { Router } from '@angular/router';

@Component({
  selector: 'app-lobby',
  imports: [FormsModule],
  templateUrl: './lobby.component.html',
  styleUrl: './lobby.component.scss'
})
export class LobbyComponent implements OnInit {
  gameRooms: RoomDetails[] = [];

  constructor(
    private signalRService: SignalRService,
    private authService: AuthService,
    private router: Router
  ) { }

  async ngOnInit() {
    try {
      await this.signalRService.on<RoomDetails[]>('ReceiveGameRoomList', (gameRooms: RoomDetails[]) => {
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
    await this.signalRService.off('ReceiveGameRoomList');
  }

  initLobby(): void {
    this.signalRService.getGameRoomList();
  }

  createGameRoom(): void {
    this.router.navigate(['/room', 'new']);
  }

  joinGameRoom(roomId: string): void {
    this.router.navigate(['/room', roomId]);
  }
}
