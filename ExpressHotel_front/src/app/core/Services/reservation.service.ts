import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from '../../Models/Common/api-response.model';
import {
  BookingRecord,
  CreateReservationRequest,
} from '../../Models/Reservation/reservation.model';

@Injectable({
  providedIn: 'root',
})
export class ReservationService {
  readonly hotelApiUrl = 'https://localhost:7214/api/Hotels';

  constructor(private http: HttpClient) {}

  ReserveRoom(hotelId: string, request: CreateReservationRequest): Observable<ApiResponse<boolean>> {
    return this.http.post<ApiResponse<boolean>>(
      `${this.hotelApiUrl}/${hotelId}/reservations`,
      request
    );
  }

  GetSavedBookings(userId: string): BookingRecord[] {
    try {
      const raw = localStorage.getItem(this.StorageKey(userId));
      return raw ? (JSON.parse(raw) as BookingRecord[]) : [];
    } catch (error) {
      console.error('Could not read locally saved bookings:', error);
      return [];
    }
  }

  SaveBooking(userId: string, booking: BookingRecord): void {
    const current = this.GetSavedBookings(userId);
    localStorage.setItem(this.StorageKey(userId), JSON.stringify([booking, ...current]));
  }

  ClearSavedBookings(userId: string): void {
    localStorage.removeItem(this.StorageKey(userId));
  }

  private StorageKey(userId: string): string {
    return `express_hotel_bookings_${userId}`;
  }
}
