import { Injectable, signal } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';
import { tap } from 'rxjs/operators';
import { AuthResponse } from '../models/auth-response';

@Injectable({ providedIn: 'root' })

export class AuthService {
  private _isAuthenticated = signal<boolean>(false);
  private _currentUser = signal<any>(null);

  currentUser$ = this._currentUser.asReadonly();
  isAuthenticated$ = this._isAuthenticated.asReadonly();

  constructor(
    private http: HttpClient,
    private router: Router
  ) {
    this.checkInitialAuth();
  }

  login(credentials: { username: string; password: string; }): Observable<AuthResponse> {
    return this.http.post<AuthResponse>('https://localhost:7153/api/auth/login', credentials).pipe(
      tap((response: AuthResponse) => {
        this._isAuthenticated.set(response.isAuthenticated);
        this._currentUser.set(response.username);
        localStorage.setItem('token', response.token);
      })
    );
  }

  logout(): void {
    this._isAuthenticated.set(false);
    localStorage.removeItem('token');
    this.router.navigate(['/login']);
  }

  hasValidToken(): boolean {
    return !!localStorage.getItem('token');
  }

  private getAuthHeaders(): HttpHeaders {
    const token = localStorage.getItem('token');
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
  }

  checkAuthStatus(): Observable<boolean> {
    return this.http.get<boolean>('https://localhost:7153/api/auth/verify', {
      headers: this.getAuthHeaders()
    }).pipe(
      tap(authenticated => {
        this._isAuthenticated.set(authenticated);
      })
    );
  }

  private checkInitialAuth(): void {
    if (this.hasValidToken()) {
      const token = this.getToken();
      const payload = this.decodeToken(token!);
      const username = payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'];
      if (username) {
        this._currentUser.set(username);
      }
      this.checkAuthStatus().subscribe();
    }
  }

  private getToken(): string | null {
    return localStorage.getItem('token');
  }

  private decodeToken(token: string): any {
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return payload;
    } catch (e) {
      return null;
    }
  }
}
