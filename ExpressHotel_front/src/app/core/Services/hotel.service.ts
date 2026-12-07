import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse, PagedResponse } from '../../Models/Common/api-response.model';
import {
  CreateHotelRequest,
  HotelModel,
  UpdateHotelRequest,
} from '../../Models/Hotel/Hotel.model';
import { LocationModel } from '../../Models/Location.model';
import { FrontRequest } from '../../Models/front-request.model';

@Injectable({
  providedIn: 'root',
})
export class HotelService {
  readonly apiUrl = 'https://localhost:7214/api/Hotels';

  constructor(private http: HttpClient) {}

  GetHotelsByLocation(location: LocationModel): Observable<ApiResponse<HotelModel[]>> {
    const params = new HttpParams()
      .set('Country', location.country ?? '')
      .set('City', location.city ?? '')
      .set('Adress', location.address ?? '');

    return this.http.get<ApiResponse<HotelModel[]>>(`${this.apiUrl}/location`, { params });
  }

  GetAllHotels(request: FrontRequest): Observable<ApiResponse<PagedResponse<HotelModel>>> {
    const params = new HttpParams()
      .set('PageNumber', request.pageNumber)
      .set('PageSize', request.pageSize)
      .set('SortBy', request.sortBy)
      .set('Ascending', request.ascending);
    return this.http.get<ApiResponse<PagedResponse<HotelModel>>>(this.apiUrl, { params });
  }

  GetHotelById(hotelId: string): Observable<ApiResponse<HotelModel>> {
    return this.http.get<ApiResponse<HotelModel>>(`${this.apiUrl}/${hotelId}`);
  }

  CreateHotel(model: CreateHotelRequest): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(this.apiUrl, model);
  }

  UpdateHotel(model: UpdateHotelRequest): Observable<void> {
    return this.http.put<void>(this.apiUrl, model);
  }

  AssignManager(hotelId: string, managerUserId: string): Observable<void> {
    return this.http.post<void>(
      `${this.apiUrl}/${hotelId}/managers`,
      JSON.stringify(managerUserId),
      { headers: { 'Content-Type': 'application/json' } }
    );
  }
}
