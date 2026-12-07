import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { ApiResponse } from '../../Models/Common/api-response.model';

@Injectable({
  providedIn: 'root',
})
export class WalletService {
  readonly apiUrl = 'https://localhost:7214/api/Wallet';

  private readonly balanceSignal = signal<number | null>(null);
  readonly balance = this.balanceSignal.asReadonly();

  constructor(private http: HttpClient) {}

  GetBalanceOfUser(): Observable<ApiResponse<number>> {
    return this.http.get<ApiResponse<number>>(this.apiUrl).pipe(
      tap(response => {
        if (response.status && Number.isFinite(response.data)) {
          this.balanceSignal.set(response.data);
        }
      })
    );
  }

  ClearBalance(): void {
    this.balanceSignal.set(null);
  }

  FillBalance(amount: number): Observable<void> {
    const params = new HttpParams().set('amount', amount.toString());
    return this.http.post<void>(this.apiUrl, null, { params });
  }
}
