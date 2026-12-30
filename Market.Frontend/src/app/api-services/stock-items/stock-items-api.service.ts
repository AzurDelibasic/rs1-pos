import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CreateStockItemCommand,
  GetStockItemByIdQueryDto,
  ListStockItemsRequest,
  ListStockItemsResponse,
  ListStockMovementsRequest,
  ListStockMovementsResponse,
  UpdateStockItemCommand
} from './stock-items-api.model';

@Injectable({
  providedIn: 'root',
})
export class StockItemsApiService {
  private readonly baseUrl = `${environment.apiUrl}/StockItems`;
  private http = inject(HttpClient);

  list(request?: ListStockItemsRequest): Observable<ListStockItemsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListStockItemsResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<GetStockItemByIdQueryDto> {
    return this.http.get<GetStockItemByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  create(payload: CreateStockItemCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  update(id: number, payload: UpdateStockItemCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  movements(id: number, request?: ListStockMovementsRequest): Observable<ListStockMovementsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListStockMovementsResponse>(`${this.baseUrl}/${id}/movements`, { params });
  }
}
