import { CurrencyPipe, DatePipe, NgFor, NgIf } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, effect, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { HeaderComponent } from '../../Components/header/header.component';
import { AuthService } from '../../core/Services/auth.service';
import { getApiErrorMessage } from '../../core/Services/api-error-message';
import { ReservationService } from '../../core/Services/reservation.service';
import { WalletService } from '../../core/Services/wallet.service';
import { BookingRecord } from '../../Models/Reservation/reservation.model';

@Component({
  selector: 'app-reservations-page',
  standalone: true,
  templateUrl: './reservations-page.html',
  styleUrl: './reservations-page.scss',
  imports: [CurrencyPipe, DatePipe, FormsModule, HeaderComponent, NgFor, NgIf, RouterLink],
})
export class ReservationsPageComponent {
  readonly session: AuthService['session'];
  bookings = signal<BookingRecord[]>([]);

  newEmail = signal('');
  emailStatusMessage = signal('');
  emailErrorMessage = signal('');
  isUpdatingEmail = signal(false);

  readonly walletBalance: WalletService['balance'];
  isLoadingBalance = signal(false);
  balanceError = signal('');
  balanceNeedsEmailConfirmation = signal(false);
  topUpAmount = signal(250);
  isToppingUp = signal(false);
  walletMessage = signal('');
  walletError = signal('');
  walletNeedsEmailConfirmation = signal(false);

  constructor(
    private authService: AuthService,
    private reservationService: ReservationService,
    private walletService: WalletService
  ) {
    this.session = authService.session;
    this.walletBalance = walletService.balance;
    effect(() => {
      const currentSession = this.session();
      if (currentSession?.userId) {
        this.loadBalance();
      } else {
        this.walletService.ClearBalance();
        this.isLoadingBalance.set(false);
      }
      this.bookings.set(
        currentSession?.userId
          ? this.reservationService.GetSavedBookings(currentSession.userId)
          : []
      );
    });
  }

  addFunds(amount: number): void {
    this.walletMessage.set('');
    this.walletError.set('');
    this.walletNeedsEmailConfirmation.set(false);

    const userId = this.session()?.userId;
    if (!userId || !Number.isFinite(amount) || amount <= 0) {
      this.walletError.set('Enter an amount greater than 0.');
      return;
    }

    this.isToppingUp.set(true);
    this.walletService.FillBalance(amount).subscribe({
      next: () => {
        this.isToppingUp.set(false);
        this.walletMessage.set(`Added $${amount.toLocaleString()} to your wallet.`);
        this.loadBalance();
      },
      error: (error: unknown) => {
        this.isToppingUp.set(false);
        if (error instanceof HttpErrorResponse && error.status === 403) {
          this.walletNeedsEmailConfirmation.set(true);
          this.walletError.set('Confirm your email before adding funds to your wallet.');
          return;
        }
        this.walletError.set(
          getApiErrorMessage(error, 'Could not add funds. Please try again.')
        );
      },
    });
  }

  private loadBalance(): void {
    if (!this.session()?.userId) {
      this.walletService.ClearBalance();
      this.isLoadingBalance.set(false);
      return;
    }

    this.walletService.ClearBalance();
    this.isLoadingBalance.set(true);
    this.balanceError.set('');
    this.balanceNeedsEmailConfirmation.set(false);
    this.walletService.GetBalanceOfUser().subscribe({
      next: response => {
        this.isLoadingBalance.set(false);
        if (!response.status || !Number.isFinite(response.data)) {
          this.walletService.ClearBalance();
          this.balanceError.set(response.errors?.join(' ') || 'Could not load your budget.');
        }
      },
      error: (error: unknown) => {
        this.isLoadingBalance.set(false);
        this.walletService.ClearBalance();
        if (error instanceof HttpErrorResponse && error.status === 403) {
          this.balanceNeedsEmailConfirmation.set(true);
          this.balanceError.set('Confirm your email to access your wallet.');
          return;
        }
        this.balanceError.set(getApiErrorMessage(error, 'Could not load wallet balance.'));
      },
    });
  }

  clearHistory(): void {
    const userId = this.session()?.userId;
    if (!userId) return;
    this.reservationService.ClearSavedBookings(userId);
    this.bookings.set([]);
  }

  submitEmail(): void {
    this.emailStatusMessage.set('');
    this.emailErrorMessage.set('');

    const userId = this.session()?.userId;
    const email = this.newEmail().trim();
    if (!userId || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
      this.emailErrorMessage.set('Enter a valid email address.');
      return;
    }

    this.isUpdatingEmail.set(true);
    this.authService.ChangeAndConfirmEmail(userId, email).subscribe({
      next: () => {
        this.isUpdatingEmail.set(false);
        this.emailStatusMessage.set(
          'Confirmation email sent. Click the link in your inbox, then sign in again to refresh your token.'
        );
        this.newEmail.set('');
      },
      error: (error: unknown) => {
        this.isUpdatingEmail.set(false);
        this.emailErrorMessage.set(getApiErrorMessage(error, 'Could not update email.'));
      },
    });
  }
}
