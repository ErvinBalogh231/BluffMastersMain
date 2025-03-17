import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { GameLobbyManagerComponent } from "../components/game-lobby-manager/game-lobby-manager.component";

@Component({
  selector: 'app-root',
  imports: [GameLobbyManagerComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  title = 'bluff-masters';
}
