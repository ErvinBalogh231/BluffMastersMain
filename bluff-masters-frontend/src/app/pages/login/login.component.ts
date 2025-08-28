import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { AuthService } from '../../services/auth-service.service';
import { ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { SignalRService } from '../../services/signalR.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss'],
  imports: [CommonModule, ReactiveFormsModule]
})
export class LoginComponent {
  loginForm: FormGroup;
  loading = false;
  errorMessage: string | null = null;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private signalRService: SignalRService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.loginForm = this.fb.group({
      username: ['', [Validators.required]],
      password: ['', [Validators.required]]
    });

    // Check for error parameter in URL
    this.route.params.subscribe(params => {
      if (params['err']) {
        this.errorMessage = this.decodeError(params['err']);
      }
    });
  }

  private decodeError(errCode: string): string {
    const errors: {[key: string]: string} = {
      'auth': 'Authentication failed',
      'session': 'Session expired',
      'banned': 'Account suspended'
    };
    return errors[errCode] || 'An error occurred';
  }

  onSubmit(): void {
    if (this.loginForm.invalid || this.authService.isAuthenticated$()!) {
      return;
    }

    this.loading = true;
    this.errorMessage = null;
    const { username, password } = this.loginForm.value;

    this.authService.login({ username, password }).subscribe({
      // After successful login
      next: () => {
        try {
          // Redirect to lobby page
          this.router.navigate(['/lobby']);
          this.loading = false;
        } catch (err) {
          this.errorMessage = 'Failed to establish SignalR connection: ', err;
          console.error(this.errorMessage);
        }
      },
      error: (err) => {
        this.loading = false;
        this.errorMessage = err || 'Login failed';
        console.error('Login error: ', this.errorMessage);
        // Optionally redirect with error code
        // this.router.navigate(['/login', { err: 'auth' }]);
      }
    });
  }
}
