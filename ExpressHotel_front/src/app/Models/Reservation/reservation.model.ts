export interface CreateReservationRequest {
  hotelId: string;
  nights: number;
  checkInDate: string;
  checkOutDate: string;
  guestUserId: string;
  roomIds: string[];
}

export interface BookingRecord {
  id: string;
  hotelId: string;
  hotelName: string;
  roomIds: string[];
  checkInDate: string;
  checkOutDate: string;
  nights: number;
  estimatedTotal: number;
  createdAt: string;
}
