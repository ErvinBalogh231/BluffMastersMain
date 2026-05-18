import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../services/auth-service.service';
import { ActivatedRoute, Router } from '@angular/router';
import { RegistrationData } from '../../models/dto/registration-data.dto';
import { first } from 'rxjs';

@Component({
  selector: 'app-registration',
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './registration.component.html',
  styleUrl: './registration.component.scss'
})
export class RegistrationComponent {
  registrationForm: FormGroup
  loading = false;
  errorMessage: string | null = null;
  selectedAvatar: string = '/avatars/1.png'; // Default avatar
  
  // Available avatars
  availableAvatars: string[] = [
    '/avatars/1.png',
    '/avatars/2.png',
    '/avatars/3.png',
    '/avatars/4.png',
    '/avatars/5.png',
    '/avatars/6.png',
    '/avatars/7.png',
    '/avatars/8.png',
    '/avatars/9.png',
    '/avatars/10.png',
    '/avatars/11.png',
    '/avatars/12.png'
  ];

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.registrationForm = this.fb.group({
      username: ['', [Validators.required]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required]],
      passwordre: ['', [Validators.required]],
      firstName: ['', [Validators.required]],
      lastName: ['', [Validators.required]]
    }, { validators: this.passwordsMatchValidator });

    this.route.params.subscribe(params => {
      if (params['err']) {
        this.errorMessage = this.decodeError(params['err']).toString();
      }
    });
  }

  private decodeError(errCode: string): string {
    const errors: {[key: string]: string} = {
    };
    return errors[errCode] || 'An error occurred';
  }

  private passwordsMatchValidator(form: FormGroup) {
    return form.get('password')?.value === form.get('passwordre')?.value
      ? null : { mismatch: true };
  }

  selectAvatar(avatarUrl: string): void {
    this.selectedAvatar = avatarUrl;
  }

  onSubmit(): void {
    if (this.registrationForm.invalid) {
      return;
    }

    this.loading = true;
    this.errorMessage = null;
    const registrationData: RegistrationData = {
      ...this.registrationForm.value,
      avatarUrl: this.selectedAvatar
    };

    this.authService.register(registrationData).subscribe({
      // After successful registration
      next: () => {
        try {
          // Redirect to lobby page
          this.router.navigate(['/lobby']);
          this.loading = false;
        } catch (err) {
          console.error(this.errorMessage);
        }
      },
      error: (err) => {
        this.loading = false;
        this.errorMessage = err || 'Login after registration failed';
        console.error('Error: ', this.errorMessage);
      }
    });
  }
}
