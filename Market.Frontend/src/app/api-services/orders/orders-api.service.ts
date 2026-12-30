import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreatedResponse } from '../../core/models/created-response';
import {
  AddOrderItemCommand,
  AddOrderPaymentCommand,
  AddOrderPaymentCommandDto,
  GetTableOrderQueryDto,
  UpdateOrderItemCommand
} from './orders-api.model';

@Injectable({
  providedIn: 'root',
})
export class OrdersApiService {
  private readonly baseUrl = `${environment.apiUrl}/Orders`;
  private http = inject(HttpClient);

  getByTable(tableId: number): Observable<GetTableOrderQueryDto | null> {
    return this.http.get<GetTableOrderQueryDto | null>(`${this.baseUrl}/table/${tableId}`);
  }

  addItem(tableId: number, payload: AddOrderItemCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(`${this.baseUrl}/table/${tableId}/items`, payload);
  }

  updateItem(orderId: number, itemId: number, payload: UpdateOrderItemCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${orderId}/items/${itemId}`, payload);
  }

  removeItem(orderId: number, itemId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${orderId}/items/${itemId}`);
  }

  addPayment(orderId: number, payload: AddOrderPaymentCommand): Observable<AddOrderPaymentCommandDto> {
    return this.http.post<AddOrderPaymentCommandDto>(`${this.baseUrl}/${orderId}/payments`, payload);
  }

  send(orderId: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${orderId}/send`, {});
  }
}
