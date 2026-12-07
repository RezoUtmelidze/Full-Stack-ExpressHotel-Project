import { NgIf } from '@angular/common';
import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { HeaderComponent } from '../../Components/header/header.component';
import { AuthService } from '../../core/Services/auth.service';
import { getApiErrorMessage } from '../../core/Services/api-error-message';

@Component({
  selector: 'app-confirm-email-page',
  standalone: true,
  templateUrl: './confirm-email-page.html',
  styleUrl: './confirm-email-page.scss',
  imports: [FormsModule, HeaderComponent, NgIf, RouterLink],
})
export class ConfirmEmailPageComponent implements OnInit {
  userId = signal('');
  token = signal('');
  isSubmitting = signal(false);
  successMessage = signal('');
  errorMessage = signal('');

  constructor(
    private route: ActivatedRoute,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    const queryParams = this.route.snapshot.queryParamMap;
    const userId = queryParams.get('userId') ?? queryParams.get('UserId') ?? '';
    const token = queryParams.get('token') ?? queryParams.get('Token') ?? '';
    this.userId.set(userId);
    this.token.set(token);

    if (userId && token) {
      this.confirm();
    }
  }

  confirm(): void {
    this.successMessage.set('');
    this.errorMessage.set('');

    const userId = this.userId().trim();
    const token = this.token().trim();
    if (!userId || !token) {
      this.errorMessage.set('Both User ID and confirmation token are required.');
      return;
    }

    this.isSubmitting.set(true);
    this.authService.ConfirmEmail(userId, token).subscribe({
      next: response => {
        this.isSubmitting.set(false);
        if (!response.status) {
          this.errorMessage.set(response.errors?.join(' ') || 'Email confirmation failed.');
          return;
        }
        this.successMessage.set('Your email has been confirmed. You can now book rooms.');
      },
      error: error => {
        this.isSubmitting.set(false);
        this.errorMessage.set(getApiErrorMessage(error, 'Could not confirm your email.'));
      },
    });
  }
}
