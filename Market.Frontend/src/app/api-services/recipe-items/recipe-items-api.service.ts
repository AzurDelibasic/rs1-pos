import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CreateRecipeItemCommand,
  GetRecipeItemByIdQueryDto,
  ListRecipeItemsRequest,
  ListRecipeItemsResponse,
  UpdateRecipeItemCommand
} from './recipe-items-api.model';

@Injectable({
  providedIn: 'root',
})
export class RecipeItemsApiService {
  private readonly baseUrl = `${environment.apiUrl}/RecipeItems`;
  private http = inject(HttpClient);

  list(request?: ListRecipeItemsRequest): Observable<ListRecipeItemsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListRecipeItemsResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<GetRecipeItemByIdQueryDto> {
    return this.http.get<GetRecipeItemByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  create(payload: CreateRecipeItemCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  update(id: number, payload: UpdateRecipeItemCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
