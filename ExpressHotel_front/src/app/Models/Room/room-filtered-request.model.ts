import { FrontRequest } from "../front-request.model";

export interface RoomFilteredRequest {
  frontRequest: FrontRequest;
  hotelCountry?: string | null;
  hotelCity?: string | null;
  hotelAddress?: string | null;
  from?: number | null;
  to?: number | null;
  hotelRating?: number | null;
  avaliable: boolean;
}