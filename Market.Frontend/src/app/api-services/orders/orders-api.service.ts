import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreatedResponse } from '../../core/models/created-response';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  AddOrderItemCommand,
  AddOrderPaymentCommand,
  AddOrderPaymentCommandDto,
  AddOrderRefundCommand,
  AddOrderRefundCommandDto,
  GetOrderByIdQueryDto,
  GetTableOrderQueryDto,
  ListReceiptsRequest,
  ListReceiptsResponse,
  UpdateOrderItemCommand,
  VoidOrderItemCommand,
  VoidOrderItemCommandDto
} from './orders-api.model';

@Injectable({
  providedIn: 'root',
})
export class OrdersApiService {
  private readonly baseUrl = `${environment.apiUrl}/Orders`;
  private http = inject(HttpClient);

  listReceipts(request?: ListReceiptsRequest): Observable<ListReceiptsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListReceiptsResponse>(`${this.baseUrl}/receipts`, { params });
  }

  getById(orderId: number): Observable<GetOrderByIdQueryDto> {
    return this.http.get<GetOrderByIdQueryDto>(`${this.baseUrl}/${orderId}`);
  }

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

  voidItem(orderId: number, itemId: number, payload: VoidOrderItemCommand): Observable<VoidOrderItemCommandDto> {
    return this.http.post<VoidOrderItemCommandDto>(`${this.baseUrl}/${orderId}/items/${itemId}/void`, payload);
  }

  addRefund(orderId: number, payload: AddOrderRefundCommand): Observable<AddOrderRefundCommandDto> {
    return this.http.post<AddOrderRefundCommandDto>(`${this.baseUrl}/${orderId}/refunds`, payload);
  }

  send(orderId: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${orderId}/send`, {});
  }
}
