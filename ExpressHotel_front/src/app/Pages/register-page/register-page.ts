import { NgFor, NgIf } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/Services/auth.service';
import { getApiErrorMessage } from '../../core/Services/api-error-message';
import { RegistrationRequest } from '../../Models/Auth/registration-request.model';

@Component({
  selector: 'app-register-page',
  standalone: true,
  templateUrl: './register-page.html',
  styleUrl: './register-page.scss',
  imports: [FormsModule, NgFor, NgIf, RouterLink],
})
export class RegisterPageComponent {
  firstName = '';
  lastName = '';
  personalNumber = '';
  phoneNumber = '';
  email = '';
  password = '';
  confirmPassword = '';

  hasSubmitted = false;
  isSubmitting = false;
  errorMessage = '';

  constructor(private authService: AuthService, private router: Router) {}

  get generatedAlias(): string {
    return `${this.firstName.trim()}${this.lastName.trim()}`;
  }

  get isEmailValid(): boolean {
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.email.trim());
  }

  get passwordRules(): { label: string; valid: boolean }[] {
    return [
      { label: 'At least 8 characters', valid: this.password.length >= 8 },
      { label: 'At least one lowercase letter', valid: /[a-z]/.test(this.password) },
      { label: 'At least one uppercase letter', valid: /[A-Z]/.test(this.password) },
      { label: 'At least one number', valid: /\d/.test(this.password) },
      { label: 'At least one special character', valid: /[^A-Za-z0-9]/.test(this.password) },
    ];
  }

  get isPasswordValid(): boolean {
    return this.passwordRules.every(rule => rule.valid);
  }

  get isFormValid(): boolean {
    return (
      this.firstName.trim().length > 0 &&
      this.firstName.trim().length <= 50 &&
      this.lastName.trim().length > 0 &&
      this.lastName.trim().length <= 255 &&
      this.personalNumber.trim().length > 0 &&
      this.personalNumber.trim().length <= 11 &&
      this.phoneNumber.trim().length > 0 &&
      this.phoneNumber.trim().length <= 20 &&
      this.isEmailValid &&
      this.isPasswordValid &&
      this.password === this.confirmPassword
    );
  }

  onRegister(): void {
    this.hasSubmitted = true;
    this.errorMessage = '';

    if (!this.isFormValid || this.isSubmitting) {
      return;
    }

    const request: RegistrationRequest = {
      firstName: this.firstName.trim(),
      lastName: this.lastName.trim(),
      personalNumber: this.personalNumber.trim(),
      phoneNumber: this.phoneNumber.trim(),
      email: this.email.trim(),
      password: this.password,
    };

    this.isSubmitting = true;
    this.authService.Register(request).subscribe({
      next: response => {
        this.isSubmitting = false;
        if (!response.status) {
          this.errorMessage =
            response.errors?.join(' ') || 'Registration failed. Please check your details.';
          return;
        }

        void this.router.navigate(['/login'], {
          queryParams: {
            alias: this.generatedAlias,
            registered: '1',
          },
        });
      },
      error: error => {
        this.isSubmitting = false;
        this.errorMessage = getApiErrorMessage(
          error,
          'Registration failed. Please check your details and try again.',
          'Unable to reach registration service. Check your connection.'
        );
      },
    });
  }
}
