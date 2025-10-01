import { Routes } from '@angular/router';
import { AuthGuard } from './core/guards/auth.guard';
import { UnauthGuard } from './core/guards/unauth.guard';

export const routes: Routes = [
  // Public routes
  { 
    path: 'login', 
    loadComponent: () => import('./pages//login/login.component').then(c => c.LoginComponent),
    canActivate: [UnauthGuard],
    title: 'Login | Poker App'
  },
  
  // Protected routes
  { 
    path: 'lobby', 
    loadComponent: () => import('./pages/lobby/lobby.component').then(c => c.LobbyComponent),
    canActivate: [AuthGuard],
    title: 'Lobby | Poker App'
  },
  
  // Game room routes (lazy loaded with additional guards)
  { 
    path: 'room/:roomId',
    loadComponent: () => import('./pages/room/room.component').then(r => r.RoomComponent),
    canActivate: [AuthGuard],
    title: 'Game Room | Poker App'
  },
  
  // Redirects
  { 
    path: '',
    redirectTo: 'lobby',
    pathMatch: 'full'
  },
  { 
    path: 'home',
    redirectTo: 'lobby',
    pathMatch: 'full'
  },

  // Error routes
  {
    path: '404', 
    loadComponent: () => import('./core/components/not-found/not-found.component').then(c => c.NotFoundComponent),
    title: 'Page Not Found | Poker App'
  },
  {
    path: '**', 
    redirectTo: '404' 
  }
];
