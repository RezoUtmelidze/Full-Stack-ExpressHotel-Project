import { LocationModel } from '../Location.model';
import { RoomModel } from '../Room/room.model';

export interface HotelModel extends LocationModel {
  id: string;
  name: string | null;
  rating: number | null;
  dtoRooms?: RoomModel[] | null;
}

export interface CreateHotelRequest {
  name: string;
  rating: number;
  country: string;
  city: string;
  address: string;
}

export interface UpdateHotelRequest {
  id: string;
  name: string;
  rating: number;
  address: string;
}
