import { CurrencyPipe, NgFor, NgIf } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, effect, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { HeaderComponent } from '../../Components/header/header.component';
import { AuthService } from '../../core/Services/auth.service';
import { getApiErrorMessage } from '../../core/Services/api-error-message';
import { ReservationService } from '../../core/Services/reservation.service';
import { RoomService } from '../../core/Services/room.service';
import { WalletService } from '../../core/Services/wallet.service';
import { HotelModel } from '../../Models/Hotel/Hotel.model';
import {
  BookingRecord,
  CreateReservationRequest,
} from '../../Models/Reservation/reservation.model';
import { extractRoomPrice, RoomModel } from '../../Models/Room/room.model';

@Component({
  selector: 'app-main-page',
  styleUrl: './main-page.scss',
  imports: [CurrencyPipe, FormsModule, HeaderComponent, NgFor, NgIf, RouterLink],
  templateUrl: './main-page.html',
})
export class MainPageComponent implements OnInit {
  readonly minPrice = 0;
  readonly maxPrice = 1000;
  readonly minGap = 50;
  readonly pageSize = 12;

  minBudget = signal(this.minPrice);
  maxBudget = signal(this.maxPrice);
  onlyAvailable = signal(false);
  hotelRating = signal<number | null>(null);
  filterCountry = signal('');
  filterCity = signal('');
  filterAddress = signal('');
  sortBy = signal('id');
  ascending = signal(true);

  pageNumber = signal(1);
  totalCount = signal(0);
  isFiltersOpen = signal(false);
  selectedHotel = signal<HotelModel | null>(null);
  allHotelRooms = signal<RoomModel[]>([]);
  rooms = signal<RoomModel[]>([]);
  isLoadingRooms = signal(false);
  roomSearchError = signal('');

  selectedRoomMap = signal<Map<string, RoomModel>>(new Map());
  checkInDate = signal('');
  checkOutDate = signal('');
  isBookingReviewOpen = signal(false);
  isBooking = signal(false);
  bookingError = signal('');
  needsEmailConfirmation = signal(false);
  isInsufficientBalance = signal(false);
  lastConfirmedBooking = signal<BookingRecord | null>(null);
  receiptHistoryWarning = signal('');

  topUpAmount = signal(250);
  isToppingUp = signal(false);
  topUpMessage = signal('');
  isLoadingBalance = signal(false);
  balanceError = signal('');
  walletNeedsEmailConfirmation = signal(false);
  readonly walletBalance: WalletService['balance'];

  inspectedRoom = signal<RoomModel | null>(null);
  isLoadingDetail = signal(false);
  roomDetailError = signal('');

  readonly totalPages = computed(() => Math.max(1, Math.ceil(this.totalCount() / this.pageSize)));
  readonly selectedRooms = computed(() => Array.from(this.selectedRoomMap().values()));
  readonly selectedCount = computed(() => this.selectedRoomMap().size);
  readonly selectedHotelName = computed(() => {
    const room = this.selectedRooms()[0];
    if (!room) return '';

    const selectedHotel = this.selectedHotel();
    return (
      (selectedHotel?.id === room.hotelId ? selectedHotel.name : null) ??
      room.hotel?.name ??
      `Hotel ${room.hotelId.slice(0, 8)}`
    );
  });
  readonly nightsCount = computed(() => {
    const checkIn = this.checkInDate();
    const checkOut = this.checkOutDate();
    if (!checkIn || !checkOut) return 0;
    const difference =
      (new Date(checkOut).getTime() - new Date(checkIn).getTime()) / (1000 * 60 * 60 * 24);
    return difference > 0 ? Math.round(difference) : 0;
  });
  readonly nightlyTotal = computed(
    () => this.selectedRooms().reduce((sum, room) => sum + this.roomPrice(room), 0)
  );
  readonly stayTotal = computed(() => this.nightlyTotal() * this.nightsCount());
  readonly isOverWalletBalance = computed(() => {
    const balance = this.walletBalance();
    return balance !== null && this.stayTotal() > balance;
  });
  readonly shortfallAmount = computed(() => {
    const balance = this.walletBalance();
    if (balance === null) return 0;
    return Math.max(0, Math.ceil((this.stayTotal() - balance) * 100) / 100);
  });
  readonly remainingBalance = computed(() => {
    const balance = this.walletBalance();
    return balance === null ? null : balance - this.stayTotal();
  });
  readonly hasCustomFilter = computed(
    () =>
      this.onlyAvailable() ||
      this.hotelRating() !== null ||
      this.filterCountry().trim().length > 0 ||
      this.filterCity().trim().length > 0 ||
      this.filterAddress().trim().length > 0 ||
      this.minBudget() > this.minPrice ||
      this.maxBudget() < this.maxPrice
  );

  constructor(
    private roomService: RoomService,
    private reservationService: ReservationService,
    private authService: AuthService,
    private walletService: WalletService
  ) {
    this.walletBalance = walletService.balance;
    effect(() => {
      if (this.authService.session()?.userId) {
        this.refreshWallet();
      } else {
        this.walletService.ClearBalance();
        this.isLoadingBalance.set(false);
      }
    });
  }

  ngOnInit(): void {
    const tomorrow = new Date();
    tomorrow.setDate(tomorrow.getDate() + 1);
    const dayAfterTomorrow = new Date(tomorrow);
    dayAfterTomorrow.setDate(dayAfterTomorrow.getDate() + 1);
    this.checkInDate.set(this.toDateInput(tomorrow));
    this.checkOutDate.set(this.toDateInput(dayAfterTomorrow));
    this.loadBrowseRooms();
  }

  get minCheckInDate(): string {
    const tomorrow = new Date();
    tomorrow.setDate(tomorrow.getDate() + 1);
    return this.toDateInput(tomorrow);
  }

  get minCheckOutDate(): string {
    const base = this.checkInDate() ? new Date(`${this.checkInDate()}T00:00:00`) : new Date();
    base.setDate(base.getDate() + 1);
    return this.toDateInput(base);
  }

  onCheckInChange(nextCheckIn: string): void {
    this.checkInDate.set(nextCheckIn);
    if (!nextCheckIn) return;

    if (!this.checkOutDate() || this.checkOutDate() <= nextCheckIn) {
      const nextOut = new Date(`${nextCheckIn}T00:00:00`);
      nextOut.setDate(nextOut.getDate() + 1);
      this.checkOutDate.set(this.toDateInput(nextOut));
    }
  }

  adjustNights(delta: number): void {
    const checkIn = this.checkInDate() || this.minCheckInDate;
    this.checkInDate.set(checkIn);
    const nextNights = Math.max(1, (this.nightsCount() || 1) + delta);
    const nextOut = new Date(`${checkIn}T00:00:00`);
    nextOut.setDate(nextOut.getDate() + nextNights);
    this.checkOutDate.set(this.toDateInput(nextOut));
  }

  roomPrice(room: RoomModel): number {
    return extractRoomPrice(room.price);
  }

  onHotelSelected(hotel: HotelModel | null): void {
    this.selectedHotel.set(hotel);
    this.selectedRoomMap.set(new Map());
    this.isBookingReviewOpen.set(false);
    this.clearBookingFeedback();

    if (!hotel) {
      this.allHotelRooms.set([]);
      this.pageNumber.set(1);
      this.loadBrowseRooms();
      return;
    }

    this.rooms.set([]);
    this.roomSearchError.set('');
    this.isLoadingRooms.set(true);

    this.roomService.GetRoomsByHotelId(hotel.id).subscribe({
      next: response => {
        this.isLoadingRooms.set(false);
        if (!response.status) {
          this.roomSearchError.set(
            response.errors?.join(' ') || 'Could not load rooms for this hotel.'
          );
          return;
        }
        this.allHotelRooms.set(response.data ?? []);
        this.applyHotelRoomFilters();
      },
      error: error => {
        console.error('Room search failed:', error);
        this.isLoadingRooms.set(false);
        this.roomSearchError.set(getApiErrorMessage(
          error,
          'Could not load rooms for this hotel. Please try again.'
        ));
      },
    });
  }

  clearHotelSelection(): void {
    this.onHotelSelected(null);
  }

  applyFilters(): void {
    this.isFiltersOpen.set(false);
    if (this.selectedHotel()) {
      this.applyHotelRoomFilters();
      return;
    }
    this.pageNumber.set(1);
    this.loadBrowseRooms();
  }

  resetFilters(): void {
    this.minBudget.set(this.minPrice);
    this.maxBudget.set(this.maxPrice);
    this.onlyAvailable.set(false);
    this.hotelRating.set(null);
    this.filterCountry.set('');
    this.filterCity.set('');
    this.filterAddress.set('');
    this.sortBy.set('id');
    this.ascending.set(true);
    this.pageNumber.set(1);

    if (this.selectedHotel()) {
      this.applyHotelRoomFilters();
    } else {
      this.loadBrowseRooms();
    }
  }

  changePage(nextPage: number): void {
    if (nextPage < 1 || nextPage > this.totalPages() || nextPage === this.pageNumber()) {
      return;
    }
    this.pageNumber.set(nextPage);
    this.loadBrowseRooms();
  }

  toggleFilters(): void {
    this.isFiltersOpen.update(open => !open);
  }

  onMinChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    const rawValue = Number(input.value);
    if (Number.isNaN(rawValue)) return;

    const upperBound = this.maxBudget() - this.minGap;
    const clampedValue = Math.min(Math.max(rawValue, this.minPrice), upperBound);
    this.minBudget.set(clampedValue);
    input.value = clampedValue.toString();
  }

  onMaxChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    const rawValue = Number(input.value);
    if (Number.isNaN(rawValue)) return;

    const lowerBound = this.minBudget() + this.minGap;
    const clampedValue = Math.max(Math.min(rawValue, this.maxPrice), lowerBound);
    this.maxBudget.set(clampedValue);
    input.value = clampedValue.toString();
  }

  toggleRoomSelection(room: RoomModel): void {
    this.clearBookingFeedback();
    if (this.selectedRoomMap().has(room.id)) {
      this.removeSelectedRoom(room.id);
      return;
    }

    if (!room.hotelId) {
      this.bookingError.set('This room is missing its hotel information and cannot be booked.');
      return;
    }
    const selectedHotelId = this.selectedRooms()[0]?.hotelId;
    if (selectedHotelId && selectedHotelId !== room.hotelId) {
      this.bookingError.set('A reservation can only include rooms from one hotel.');
      return;
    }

    this.selectedRoomMap.update(current => new Map(current).set(room.id, room));
  }

  removeSelectedRoom(roomId: string): void {
    this.selectedRoomMap.update(current => {
      const next = new Map(current);
      next.delete(roomId);
      return next;
    });
  }

  clearSelection(): void {
    this.selectedRoomMap.set(new Map());
    this.isBookingReviewOpen.set(false);
    this.clearBookingFeedback();
  }

  isRoomSelected(roomId: string): boolean {
    return this.selectedRoomMap().has(roomId);
  }

  openBookingReview(): void {
    this.clearBookingFeedback();
    if (this.selectedCount() === 0) {
      this.bookingError.set('Select at least one room first.');
      return;
    }
    if (this.selectedRooms().some(room => !room.hotelId)) {
      this.bookingError.set('Selected room(s) are missing hotel information.');
      return;
    }
    if (new Set(this.selectedRooms().map(room => room.hotelId)).size !== 1) {
      this.bookingError.set('A reservation can only include rooms from one hotel.');
      return;
    }
    if (this.nightsCount() <= 0) {
      this.bookingError.set('Check-out date must be after check-in date.');
      return;
    }
    this.isBookingReviewOpen.set(true);
  }

  closeBookingReview(): void {
    this.isBookingReviewOpen.set(false);
  }

  inspectRoom(room: RoomModel): void {
    this.isLoadingDetail.set(true);
    this.roomDetailError.set('');
    this.inspectedRoom.set(room);
    this.roomService.GetRoomById(room.id).subscribe({
      next: response => {
        this.isLoadingDetail.set(false);
        if (response.status && response.data) {
          this.inspectedRoom.set(response.data);
        } else {
          this.roomDetailError.set(response.errors?.join(' ') || 'Could not load room details.');
        }
      },
      error: error => {
        this.isLoadingDetail.set(false);
        this.roomDetailError.set(getApiErrorMessage(error, 'Could not load room details.'));
      },
    });
  }

  closeInspect(): void {
    this.inspectedRoom.set(null);
    this.roomDetailError.set('');
  }

  bookSelectedRooms(): void {
    this.clearBookingFeedback();

    const selectedRooms = this.selectedRooms();
    const nights = this.nightsCount();
    if (selectedRooms.length === 0) {
      this.bookingError.set('Select at least one room to reserve.');
      return;
    }
    if (selectedRooms.some(room => !room.hotelId)) {
      this.bookingError.set('Selected room(s) are missing hotel information.');
      return;
    }
    const hotelId = selectedRooms[0].hotelId;
    if (selectedRooms.some(room => room.hotelId !== hotelId)) {
      this.bookingError.set('A reservation can only include rooms from one hotel.');
      return;
    }
    if (nights <= 0) {
      this.bookingError.set('Check-out date must be after check-in date.');
      return;
    }
    if (this.isOverWalletBalance()) {
      this.isInsufficientBalance.set(true);
      this.bookingError.set(
        'Your wallet balance is lower than the stay total. Top up your wallet and try again.'
      );
      return;
    }

    const session = this.authService.GetUserSession();
    if (!session?.userId) {
      this.bookingError.set('Your session expired. Please sign in again.');
      return;
    }

    const roomIds = selectedRooms.map(room => room.id);
    const hotelName = this.selectedHotelName();
    const checkInDate = this.checkInDate();
    const checkOutDate = this.checkOutDate();
    const estimatedTotal = this.stayTotal();
    const request: CreateReservationRequest = {
      hotelId,
      nights,
      checkInDate: `${checkInDate}T00:00:00`,
      checkOutDate: `${checkOutDate}T00:00:00`,
      guestUserId: session.userId,
      roomIds,
    };

    this.isBooking.set(true);
    this.reservationService.ReserveRoom(hotelId, request).subscribe({
      next: response => {
        this.isBooking.set(false);
        if (!response.status) {
          this.bookingError.set(response.errors?.join(' ') || 'Reservation failed.');
          return;
        }

        const booking: BookingRecord = {
          id: crypto.randomUUID(),
          hotelId,
          hotelName,
          roomIds,
          checkInDate,
          checkOutDate,
          nights,
          estimatedTotal,
          createdAt: new Date().toISOString(),
        };
        try {
          this.reservationService.SaveBooking(session.userId, booking);
          this.receiptHistoryWarning.set('');
        } catch (error) {
          console.error('Reservation succeeded but local history could not be saved:', error);
          this.receiptHistoryWarning.set(
            'The reservation succeeded, but this browser could not save it to local history.'
          );
        }
        this.lastConfirmedBooking.set(booking);
        this.isBookingReviewOpen.set(false);
        this.selectedRoomMap.set(new Map());
        this.refreshWallet();
      },
      error: (error: unknown) => {
        this.isBooking.set(false);
        if (error instanceof HttpErrorResponse && error.status === 403) {
          const apiMessage = getApiErrorMessage(error, '').trim();
          if (apiMessage.toLowerCase().includes('budget')) {
            this.isInsufficientBalance.set(true);
            this.bookingError.set(
              'Your wallet balance is lower than the stay total. Top up your wallet and try again.'
            );
          } else {
            this.needsEmailConfirmation.set(true);
            this.walletNeedsEmailConfirmation.set(true);
            this.bookingError.set(
              apiMessage ||
                'Your email must be confirmed before making a reservation.'
            );
          }
          return;
        }
        this.bookingError.set(
          getApiErrorMessage(error, 'Could not complete reservation. Please try again.')
        );
      },
    });
  }

  topUpWallet(amount: number): void {
    const userId = this.authService.GetUserSession()?.userId;
    if (!userId || !Number.isFinite(amount) || amount <= 0) {
      this.bookingError.set('Enter an amount greater than 0.');
      return;
    }

    this.bookingError.set('');
    this.topUpMessage.set('');
    this.needsEmailConfirmation.set(false);
    this.isToppingUp.set(true);
    this.walletService.FillBalance(amount).subscribe({
      next: () => {
        this.isToppingUp.set(false);
        this.isInsufficientBalance.set(false);
        this.topUpMessage.set(`Added ${amount.toLocaleString()} to your wallet.`);
        this.refreshWallet();
      },
      error: (error: unknown) => {
        this.isToppingUp.set(false);
        if (error instanceof HttpErrorResponse && error.status === 403) {
          this.needsEmailConfirmation.set(true);
          this.walletNeedsEmailConfirmation.set(true);
          this.bookingError.set('Confirm your email before topping up your wallet.');
          return;
        }
        this.bookingError.set(
          getApiErrorMessage(error, 'Could not add funds. Please try again.')
        );
      },
    });
  }

  dismissConfirmation(): void {
    this.lastConfirmedBooking.set(null);
    this.receiptHistoryWarning.set('');
  }

  private clearBookingFeedback(): void {
    this.bookingError.set('');
    this.needsEmailConfirmation.set(false);
    this.isInsufficientBalance.set(false);
    this.topUpMessage.set('');
  }

  private refreshWallet(): void {
    if (!this.authService.session()?.userId) {
      this.walletService.ClearBalance();
      this.isLoadingBalance.set(false);
      return;
    }

    this.walletService.ClearBalance();
    this.isLoadingBalance.set(true);
    this.balanceError.set('');
    this.walletNeedsEmailConfirmation.set(false);
    this.walletService.GetBalanceOfUser().subscribe({
      next: response => {
        this.isLoadingBalance.set(false);
        if (!response.status || !Number.isFinite(response.data)) {
          this.walletService.ClearBalance();
          this.balanceError.set(response.errors?.join(' ') || 'Could not load wallet balance.');
        }
      },
      error: (error: unknown) => {
        this.isLoadingBalance.set(false);
        this.walletService.ClearBalance();
        if (error instanceof HttpErrorResponse && error.status === 403) {
          this.walletNeedsEmailConfirmation.set(true);
          return;
        }
        this.balanceError.set(getApiErrorMessage(error, 'Could not load wallet balance.'));
      },
    });
  }

  private applyHotelRoomFilters(): void {
    const minBudget = this.minBudget();
    const maxBudget = this.maxBudget();
    const sortBy = this.sortBy();
    const ascending = this.ascending();
    let filtered = this.allHotelRooms().filter(room => {
      const price = this.roomPrice(room);
      return price >= minBudget && price <= maxBudget;
    });

    filtered = filtered.sort((a, b) => {
      const diff = sortBy === 'price'
        ? this.roomPrice(a) - this.roomPrice(b)
        : a.id.localeCompare(b.id);
      return ascending ? diff : -diff;
    });

    this.rooms.set(filtered);
    this.totalCount.set(filtered.length);
  }

  private loadBrowseRooms(): void {
    this.isLoadingRooms.set(true);
    this.roomSearchError.set('');

    const request$ = this.hasCustomFilter()
      ? this.roomService.GetAllRoomsByFilter({
          frontRequest: {
            pageNumber: this.pageNumber(),
            pageSize: this.pageSize,
            sortBy: this.sortBy(),
            ascending: this.ascending(),
          },
          hotelCountry: this.filterCountry().trim() || null,
          hotelCity: this.filterCity().trim() || null,
          hotelAddress: this.filterAddress().trim() || null,
          from: this.minBudget(),
          to: this.maxBudget(),
          hotelRating: this.hotelRating(),
          avaliable: this.onlyAvailable(),
        })
      : this.roomService.GetAllRooms({
          pageNumber: this.pageNumber(),
          pageSize: this.pageSize,
          sortBy: this.sortBy(),
          ascending: this.ascending(),
        });

    request$.subscribe({
      next: response => {
        this.isLoadingRooms.set(false);
        if (!response.status || !response.data) {
          this.roomSearchError.set(response.errors?.join(' ') || 'Could not load rooms.');
          this.rooms.set([]);
          return;
        }
        const rooms = response.data.items ?? [];
        this.rooms.set(rooms);
        this.totalCount.set(response.data.totalCount ?? rooms.length);
      },
      error: error => {
        console.error('Failed to load rooms:', error);
        this.isLoadingRooms.set(false);
        this.roomSearchError.set(
          getApiErrorMessage(error, 'Could not load rooms. Please try again.')
        );
        this.rooms.set([]);
      },
    });
  }

  private toDateInput(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }
}
