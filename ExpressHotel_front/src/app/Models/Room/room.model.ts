import { HotelModel } from '../Hotel/Hotel.model';

export interface SqlMoneyValue {
  isNull?: boolean;
  value?: number;
  Value?: number;
}

export interface RoomReservationSummary {
  id?: string | null;
  hotelId?: string | null;
  guestUserId: string;
  roomId?: string | null;
  checkInDate: string;
}

export interface RoomModel {
  id: string;
  price: number | SqlMoneyValue;
  hotelId: string;
  hotel?: HotelModel | null;
  dtoReservations?: RoomReservationSummary[] | null;
}

export interface CreateRoomRequest {
  name: string;
  price: number;
  hotelId: string;
}

export interface UpdateRoomRequest {
  id: string;
  name?: string | null;
  price?: number | null;
}

export function extractRoomPrice(price: number | SqlMoneyValue | null | undefined): number {
  if (typeof price === 'number') {
    return Number.isFinite(price) ? price : 0;
  }
  if (price && typeof price === 'object' && !price.isNull) {
    const parsed = Number(price.value ?? price.Value);
    return Number.isFinite(parsed) ? parsed : 0;
  }
  return 0;
}
