import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../../services/auth-service.service';
import { SignalRService } from '../../../services/signalR.service';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatToolbarModule } from '@angular/material/toolbar';
import { User } from '../../../models/user';
import { Signal } from '@angular/core';

@Component({
  selector: 'app-navbar',
  imports: [MatToolbarModule, MatButtonModule, MatIconModule],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.scss'
})
export class NavbarComponent {
  userSignal: Signal<User>;

  constructor(
    private router: Router,
    private authService: AuthService,
    private signalRService: SignalRService
  ) {
    this.userSignal = this.authService.currentUser$;
  }

  onExit(): void {
    const url = this.router.url;
    if (url.startsWith('/lobby')) {
      this.authService.logout();
    } else if (url.startsWith('/register')) {
      this.router.navigate(['/login']);
    } else {
      this.signalRService.leaveGameRoom();
      this.router.navigate(['/lobby']);
    }
  }

  shouldShowExitButton(): boolean {
    const url = this.router.url;
    // Mutasd a gombot, ha be van jelentkezve VAGY regisztrációs oldalon van
    return this.authService.isAuthenticated$() || url.startsWith('/register');
  }
}
