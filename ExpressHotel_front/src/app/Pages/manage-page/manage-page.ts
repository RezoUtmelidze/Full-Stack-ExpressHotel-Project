import { CurrencyPipe, NgFor, NgIf } from '@angular/common';
import { Component, computed, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HeaderComponent } from '../../Components/header/header.component';
import { AuthService } from '../../core/Services/auth.service';
import { getApiErrorMessage } from '../../core/Services/api-error-message';
import { HotelService } from '../../core/Services/hotel.service';
import { RoomService } from '../../core/Services/room.service';
import { HotelModel } from '../../Models/Hotel/Hotel.model';
import { extractRoomPrice, RoomModel } from '../../Models/Room/room.model';

@Component({
  selector: 'app-manage-page',
  standalone: true,
  templateUrl: './manage-page.html',
  styleUrl: './manage-page.scss',
  imports: [CurrencyPipe, FormsModule, HeaderComponent, NgFor, NgIf],
})
export class ManagePageComponent {
  statusMessage = signal('');
  errorMessage = signal('');

  newHotelName = signal('');
  newHotelRating = signal(5);
  newHotelCountry = signal('');
  newHotelCity = signal('');
  newHotelAddress = signal('');

  editHotelId = signal('');
  editHotelName = signal('');
  editHotelRating = signal(5);
  editHotelAddress = signal('');

  assignHotelId = signal('');
  assignManagerUserId = signal('');

  manageHotelId = signal('');
  hotelRooms = signal<RoomModel[]>([]);
  newRoomName = signal('');
  newRoomPrice = signal(100);

  updateRoomId = signal('');
  updateRoomName = signal('');
  updateRoomPrice = signal<number | null>(null);

  readonly isAdmin = computed(() => this.authService.HasAnyRole(['admin']));
  readonly isManager = computed(() => this.authService.HasAnyRole(['manager']));

  constructor(
    private authService: AuthService,
    private hotelService: HotelService,
    private roomService: RoomService
  ) {}

  roomPrice(room: RoomModel): number {
    return extractRoomPrice(room.price);
  }

  onHotelPicked(hotel: HotelModel | null): void {
    if (!hotel) return;
    this.editHotelId.set(hotel.id);
    this.editHotelName.set(hotel.name ?? '');
    this.editHotelRating.set(hotel.rating ?? 5);
    this.editHotelAddress.set(hotel.address ?? '');
    this.assignHotelId.set(hotel.id);
    this.manageHotelId.set(hotel.id);
    if (this.isManager()) {
      this.loadHotelRooms();
    }
  }

  createHotel(): void {
    this.clearMessages();
    this.hotelService
      .CreateHotel({
        name: this.newHotelName().trim(),
        rating: Number(this.newHotelRating()),
        country: this.newHotelCountry().trim(),
        city: this.newHotelCity().trim(),
        address: this.newHotelAddress().trim(),
      })
      .subscribe({
        next: res => {
          if (!res.status) {
            this.errorMessage.set(res.errors?.join(' ') || 'Hotel creation failed.');
            return;
          }
          this.statusMessage.set(`Hotel created with ID: ${res.data}`);
          this.newHotelName.set('');
          this.newHotelCountry.set('');
          this.newHotelCity.set('');
          this.newHotelAddress.set('');
        },
        error: err => this.handleError(err),
      });
  }

  updateHotel(): void {
    this.clearMessages();
    this.hotelService
      .UpdateHotel({
        id: this.editHotelId().trim(),
        name: this.editHotelName().trim(),
        rating: Number(this.editHotelRating()),
        address: this.editHotelAddress().trim(),
      })
      .subscribe({
        next: () => {
          this.statusMessage.set('Hotel updated successfully.');
        },
        error: err => this.handleError(err),
      });
  }

  assignManager(): void {
    this.clearMessages();
    this.hotelService
      .AssignManager(this.assignHotelId().trim(), this.assignManagerUserId().trim())
      .subscribe({
        next: () => {
          this.statusMessage.set('Manager assigned to hotel.');
          this.assignManagerUserId.set('');
        },
        error: err => this.handleError(err),
      });
  }

  loadHotelRooms(): void {
    this.clearMessages();
    if (!this.manageHotelId().trim()) return;
    this.roomService.GetRoomsByHotelId(this.manageHotelId().trim()).subscribe({
      next: response => {
        if (!response.status) {
          this.errorMessage.set(response.errors?.join(' ') || 'Could not load rooms.');
          this.hotelRooms.set([]);
          return;
        }
        this.hotelRooms.set(response.data ?? []);
      },
      error: err => this.handleError(err),
    });
  }

  createRoom(): void {
    this.clearMessages();
    this.roomService
      .CreateRoom(this.manageHotelId().trim(), {
        name: this.newRoomName().trim(),
        price: Number(this.newRoomPrice()),
        hotelId: this.manageHotelId().trim(),
      })
      .subscribe({
        next: res => {
          if (!res.status) {
            this.errorMessage.set(res.errors?.join(' ') || 'Room creation failed.');
            return;
          }
          this.statusMessage.set(`Room created (${res.data}).`);
          this.newRoomName.set('');
          this.loadHotelRooms();
        },
        error: err => this.handleError(err),
      });
  }

  prepareRoomUpdate(room: RoomModel): void {
    this.updateRoomId.set(room.id);
    this.updateRoomPrice.set(this.roomPrice(room));
  }

  updateRoom(): void {
    this.clearMessages();
    this.roomService
      .UpdateRoom({
        id: this.updateRoomId().trim(),
        name: this.updateRoomName().trim() || null,
        price: this.updateRoomPrice(),
      })
      .subscribe({
        next: () => {
          this.statusMessage.set('Room updated.');
          this.updateRoomId.set('');
          this.updateRoomName.set('');
          this.updateRoomPrice.set(null);
          this.loadHotelRooms();
        },
        error: err => this.handleError(err),
      });
  }

  deleteRoom(roomId: string): void {
    this.clearMessages();
    this.roomService.DeleteRoom(roomId).subscribe({
      next: response => {
        if (!response.status) {
          this.errorMessage.set(response.errors?.join(' ') || 'Room deletion failed.');
          return;
        }
        this.statusMessage.set('Room deleted.');
        this.loadHotelRooms();
      },
      error: err => this.handleError(err),
    });
  }

  private clearMessages(): void {
    this.statusMessage.set('');
    this.errorMessage.set('');
  }

  private handleError(error: unknown): void {
    this.errorMessage.set(
      getApiErrorMessage(error, 'Operation failed. Verify inputs and try again.')
    );
  }
}
