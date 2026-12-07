import { NgFor, NgIf } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/Services/auth.service';
import { getApiErrorMessage } from '../../core/Services/api-error-message';
import { LoginRequest } from '../../Models/Auth/login-request.model';

@Component({
  selector: 'app-login-page',
  standalone: true,
  styleUrl: './login-page.scss',
  templateUrl: './login-page.html',
  imports: [NgFor, NgIf, RouterLink],
})
export class LoginPageComponent implements OnInit {
  constructor(
    private authService: AuthService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    const aliasParam = this.route.snapshot.queryParamMap.get('alias');
    const registeredParam = this.route.snapshot.queryParamMap.get('registered');
    if (aliasParam) {
      this.Alias = aliasParam;
    }
    if (registeredParam === '1') {
      this.SuccessMessage =
        'Account created! Check your email for the confirmation link before booking, then sign in.';
    }
  }

  Alias = '';
  Password = '';
  IsSubmitting = false;
  HasSubmitted = false;
  ErrorMessage = '';
  SuccessMessage = '';

  get PasswordRules(): { label: string; valid: boolean }[] {
    return [
      { label: 'At least 8 characters', valid: this.Password.length >= 8 },
      { label: 'At least one lowercase letter', valid: /[a-z]/.test(this.Password) },
      { label: 'At least one uppercase letter', valid: /[A-Z]/.test(this.Password) },
      { label: 'At least one number', valid: /\d/.test(this.Password) },
      { label: 'At least one special character', valid: /[^A-Za-z0-9]/.test(this.Password) },
    ];
  }

  get IsPasswordValid(): boolean {
    return this.PasswordRules.every(rule => rule.valid);
  }

  OnAliasChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.Alias = input.value;
    this.ErrorMessage = '';
  }

  OnPasswordChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.Password = input.value;
    this.ErrorMessage = '';
  }

  OnLogin(event: Event): void {
    event.preventDefault();
    this.HasSubmitted = true;
    this.ErrorMessage = '';

    if (!this.Alias.trim() || !this.IsPasswordValid || this.IsSubmitting) {
      return;
    }

    const request: LoginRequest = {
      alias: this.Alias.trim(),
      password: this.Password,
    };

    this.IsSubmitting = true;
    this.authService.Login(request).subscribe({
      next: response => {
        this.IsSubmitting = false;
        if (!response.status) {
          this.ErrorMessage = response.errors?.join(' ') || 'Login failed. Check your details and try again.';
          return;
        }

        if (!response.data?.accessToken || !response.data.refreshToken) {
          this.ErrorMessage = 'Login succeeded, but the server did not return valid authentication tokens.';
          return;
        }

        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
        const destination = returnUrl?.startsWith('/') && !returnUrl.startsWith('//')
          ? returnUrl
          : '/';
        void this.router.navigateByUrl(destination);
      },
      error: error => {
        this.IsSubmitting = false;
        this.ErrorMessage = this.GetLoginErrorMessage(error);
      },
    });
  }

  private GetLoginErrorMessage(error: unknown): string {
    return getApiErrorMessage(
      error,
      'Login failed. Check your details and try again.',
      'Unable to reach the login service. Check your connection and try again.'
    );
  }
}
