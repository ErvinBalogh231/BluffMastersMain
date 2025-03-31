import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs/internal/BehaviorSubject';

@Injectable({
  providedIn: 'root'
})

// This service is used to manage the game state across components
export class GameStateService {
  private gameLobbyIdSubject = new BehaviorSubject<string | null>(null);
  private playerNameSubject = new BehaviorSubject<string | null>(null);

  gameLobbyId$ = this.gameLobbyIdSubject.asObservable();
  playerName$ = this.playerNameSubject.asObservable();

  constructor() { }

  setGameLobbyId(gameLobbyId: string | null): void {
    this.gameLobbyIdSubject.next(gameLobbyId);
  }

  setPlayerName(playerName: string | null): void {
    this.playerNameSubject.next(playerName);
  }

  getGameLobbyId(): string | null {
    return this.gameLobbyIdSubject.getValue();
  }

  getPlayerName(): string | null {
    return this.playerNameSubject.getValue();
  }

  clearGameState(): void {
    this.gameLobbyIdSubject.next(null);
    this.playerNameSubject.next(null);
  }
}
