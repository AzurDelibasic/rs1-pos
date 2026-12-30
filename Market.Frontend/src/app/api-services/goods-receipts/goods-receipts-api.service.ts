import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CreateGoodsReceiptCommand,
  GetGoodsReceiptByIdQueryDto,
  ListGoodsReceiptsRequest,
  ListGoodsReceiptsResponse,
  UpdateGoodsReceiptCommand
} from './goods-receipts-api.model';

@Injectable({
  providedIn: 'root',
})
export class GoodsReceiptsApiService {
  private readonly baseUrl = `${environment.apiUrl}/GoodsReceipts`;
  private http = inject(HttpClient);

  list(request?: ListGoodsReceiptsRequest): Observable<ListGoodsReceiptsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListGoodsReceiptsResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<GetGoodsReceiptByIdQueryDto> {
    return this.http.get<GetGoodsReceiptByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  create(payload: CreateGoodsReceiptCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  update(id: number, payload: UpdateGoodsReceiptCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  post(id: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/post`, {});
  }
}
