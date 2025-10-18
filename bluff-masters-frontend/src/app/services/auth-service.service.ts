import { Injectable, signal } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';
import { tap } from 'rxjs/operators';
import { AuthResponse } from '../models/dto/auth-response.dto';
import { UserInfoResponse } from '../models/dto/user-info-response.dto';
import { User } from '../models/user';
import { RegistrationData } from '../models/dto/registration-data.dto';

const API_BASE_URL = 'https://localhost:7153/';

@Injectable({ 
  providedIn: 'root' 
})
export class AuthService {
  private _isAuthenticated = signal<boolean>(false);
  private _currentUser = signal<User>(new User());

  currentUser$ = this._currentUser.asReadonly();
  isAuthenticated$ = this._isAuthenticated.asReadonly();

  constructor(
    private http: HttpClient,
    private router: Router
  ) {
    this.checkInitialAuth();
  }

  register(registrationData: RegistrationData): Observable<any> {
    return this.http.post<AuthResponse>(API_BASE_URL + 'api/registration', registrationData).pipe(
      tap((response: AuthResponse) => {
        this._isAuthenticated.set(response.isAuthenticated);
        sessionStorage.setItem('token', response.token);
        this.fetchUserInfo().subscribe();
      })
    );
  }

  login(credentials: { username: string; password: string; }): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(API_BASE_URL + 'api/auth/login', credentials).pipe(
      tap((response: AuthResponse) => {
        this._isAuthenticated.set(response.isAuthenticated);
        sessionStorage.setItem('token', response.token);
        this.fetchUserInfo().subscribe();
      })
    );
  }

  logout(): void {
    this._isAuthenticated.set(false);
    sessionStorage.removeItem('token');
    this._currentUser.set(new User());
    this.router.navigate(['/login']);
  }

  hasValidToken(): boolean {
    return !!sessionStorage.getItem('token');
  }

  private getAuthHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('token');
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
  }

  checkAuthStatus(): Observable<boolean> {
    return this.http.get<boolean>(API_BASE_URL + 'api/auth/verify', {
      headers: this.getAuthHeaders()
    }).pipe(
      tap(authenticated => {
        this._isAuthenticated.set(authenticated);
      })
    );
  }
  
  fetchUserInfo(): Observable<UserInfoResponse> {
    return this.http.get<UserInfoResponse>(API_BASE_URL + 'api/auth/me', {
      headers: this.getAuthHeaders()
    }).pipe(
      tap(userInfo => {
        const user = new User();
        user.username = userInfo.username;
        user.avatarUrl = userInfo.avatarUrl;
        user.accountBalance = userInfo.accountBalance;
        this._currentUser.set(user);
      })
    );
  }

  private checkInitialAuth(): void {
    if (this.hasValidToken()) {
      this.checkAuthStatus().subscribe(authenticated => {
        if (authenticated) {
          this.fetchUserInfo().subscribe();
        }
      });
    }
  }

  private getToken(): string | null {
    return sessionStorage.getItem('token');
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
