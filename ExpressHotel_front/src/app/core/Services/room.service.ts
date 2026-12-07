import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { catchError, map, Observable, of, throwError } from 'rxjs';
import { ApiResponse, PagedResponse } from '../../Models/Common/api-response.model';
import { FrontRequest } from '../../Models/front-request.model';
import { RoomFilteredRequest } from '../../Models/Room/room-filtered-request.model';
import {
  CreateRoomRequest,
  extractRoomPrice,
  RoomModel,
  UpdateRoomRequest,
} from '../../Models/Room/room.model';

@Injectable({
  providedIn: 'root',
})
export class RoomService {
  readonly apiUrl = 'https://localhost:7214/api/Rooms';
  readonly hotelApiUrl = 'https://localhost:7214/api/Hotels';

  constructor(private http: HttpClient) {}

  GetAllRooms(request: FrontRequest): Observable<ApiResponse<PagedResponse<RoomModel>>> {
    const params = new HttpParams()
      .set('PageNumber', request.pageNumber)
      .set('PageSize', request.pageSize)
      .set('SortBy', request.sortBy)
      .set('Ascending', request.ascending);

    return this.http.get<ApiResponse<PagedResponse<RoomModel>>>(this.apiUrl, { params });
  }

  GetAllRoomsByFilter(
    request: RoomFilteredRequest
  ): Observable<ApiResponse<PagedResponse<RoomModel>>> {
    let params = new HttpParams()
      .set('FrontRequest.PageNumber', request.frontRequest.pageNumber)
      .set('FrontRequest.PageSize', request.frontRequest.pageSize)
      .set('FrontRequest.SortBy', request.frontRequest.sortBy || 'id')
      .set('FrontRequest.Ascending', request.frontRequest.ascending)
      .set('HotelCountry', request.hotelCountry ?? '')
      .set('HotelCity', request.hotelCity ?? '')
      .set('HotelAddress', request.hotelAddress ?? '')
      .set('From', (request.from ?? 0).toString())
      .set('To', (request.to ?? 100000).toString())
      .set('Avaliable', String(request.avaliable));

    if (request.hotelRating !== null && request.hotelRating !== undefined) {
      params = params.set('HotelRating', request.hotelRating.toString());
    }

    return this.http
      .get<ApiResponse<PagedResponse<RoomModel>>>(`${this.apiUrl}/filter`, { params })
      .pipe(
        map(response => {
          if (!response.status || !response.data?.items) {
            return response;
          }

          const min = request.from ?? 0;
          const max = request.to ?? Number.MAX_SAFE_INTEGER;
          const filteredItems = response.data.items.filter(room => {
            const price = extractRoomPrice(room.price);
            return price >= min && price <= max;
          });

          return {
            ...response,
            data: {
              ...response.data,
              items: filteredItems,
              totalCount:
                filteredItems.length === response.data.items.length
                  ? response.data.totalCount
                  : filteredItems.length,
            },
          };
        })
      );
  }

  GetRoomsByHotelId(hotelId: string): Observable<ApiResponse<RoomModel[]>> {
    const params = new HttpParams().set('hotelId', hotelId);

    return this.http.get<ApiResponse<RoomModel[]>>(`${this.apiUrl}/hotelId`, { params }).pipe(
      catchError((error: unknown) => {
        if (error instanceof HttpErrorResponse && error.status === 404) {
          return of({
            status: true,
            statusCode: 200,
            data: [],
            errors: [],
          });
        }
        return throwError(() => error);
      })
    );
  }

  GetRoomById(roomId: string): Observable<ApiResponse<RoomModel>> {
    return this.http.get<ApiResponse<RoomModel>>(`${this.apiUrl}/${roomId}`);
  }

  CreateRoom(hotelId: string, model: CreateRoomRequest): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.hotelApiUrl}/${hotelId}/rooms`, model);
  }

  UpdateRoom(model: UpdateRoomRequest): Observable<void> {
    return this.http.put<void>(this.apiUrl, model);
  }

  DeleteRoom(roomId: string): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.apiUrl}/${roomId}`);
  }
}
