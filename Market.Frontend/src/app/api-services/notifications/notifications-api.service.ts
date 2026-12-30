import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { ListNotificationsRequest, ListNotificationsResponse } from './notifications-api.model';

@Injectable({
  providedIn: 'root',
})
export class NotificationsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Notifications`;
  private http = inject(HttpClient);

  list(request?: ListNotificationsRequest): Observable<ListNotificationsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListNotificationsResponse>(this.baseUrl, { params });
  }

  unreadCount(): Observable<number> {
    return this.http.get<number>(`${this.baseUrl}/unread-count`);
  }

  markRead(id: number): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}/read`, {});
  }

  markAllRead(): Observable<number> {
    return this.http.put<number>(`${this.baseUrl}/read-all`, {});
  }
}
