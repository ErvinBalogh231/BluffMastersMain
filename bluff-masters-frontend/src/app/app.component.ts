import { Component, OnInit } from '@angular/core';
import { Router, NavigationStart, NavigationEnd, RouterOutlet, RouterModule } from '@angular/router';
import { AuthService } from './services/auth-service.service';
import { NavbarComponent } from "./core/components/navbar/navbar.component";


@Component({
  selector: 'app-root',
  imports: [
    RouterOutlet,
    RouterModule,
    NavbarComponent
  ],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent implements OnInit {
  loading = false;

  constructor(
    private authService: AuthService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.setupRouterEvents();
    this.checkInitialAuth();
  }

  private setupRouterEvents(): void {
    this.router.events.subscribe(event => {
      if (event instanceof NavigationStart) {
        this.loading = true;
      }
      if (event instanceof NavigationEnd) {
        this.loading = false;
        // this.checkAuthRedirect();
      }
    });
  }

  private checkInitialAuth(): void {
    if (this.authService.hasValidToken()) {
      this.authService.checkAuthStatus().subscribe({
        next: () => {
          if (this.router.url === '/') {
            this.router.navigate(['/lobby']);
          }
        },
        error: () => {
          this.authService.logout();
        }
      });
    }
  }

  // private checkAuthRedirect(): void {
  //   if (this.authService.isAuthenticated$() && this.router.url.includes('/login')) {
  //     this.router.navigate(['/lobby']);
  //   } else if (!this.authService.isAuthenticated$()
  //             && !this.router.url.includes('/login')
  //             && !this.router.url.includes('/register')) {
  //     this.router.navigate(['/login']);
  //   }
  // }
}
