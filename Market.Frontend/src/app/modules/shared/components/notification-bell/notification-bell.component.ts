import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { timer } from 'rxjs';
import { NotificationsApiService } from '../../../../api-services/notifications/notifications-api.service';
import {
  ListNotificationsQueryDto,
  ListNotificationsRequest,
  NotificationType
} from '../../../../api-services/notifications/notifications-api.model';
import { stockUnitKeys } from '../../../../api-services/stock-items/stock-items-api.model';
import { createPaging } from '../../../../core/models/paging/paging-utils';

@Component({
  selector: 'app-notification-bell',
  standalone: false,
  templateUrl: './notification-bell.component.html',
  styleUrl: './notification-bell.component.scss',
})
export class NotificationBellComponent implements OnInit {
  private api = inject(NotificationsApiService);
  private router = inject(Router);
  private destroyRef = inject(DestroyRef);

  private readonly refreshIntervalMs = 30000;

  unreadCount = 0;
  notifications: ListNotificationsQueryDto[] = [];
  onlyUnread = false;
  isLoading = false;
  unitKeys = stockUnitKeys;
  readonly NotificationType = NotificationType;

  ngOnInit(): void {
    timer(0, this.refreshIntervalMs)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.loadUnreadCount());
  }

  private loadUnreadCount(): void {
    this.api.unreadCount().subscribe({
      next: (count) => this.unreadCount = count,
      error: (err) => console.error('Load unread notifications error:', err)
    });
  }

  onMenuOpened(): void {
    this.loadNotifications();
  }

  loadNotifications(): void {
    const request = new ListNotificationsRequest();
    request.paging = createPaging(1, 10);
    request.onlyUnread = this.onlyUnread ? true : null;

    this.isLoading = true;
    this.api.list(request).subscribe({
      next: (response) => {
        this.notifications = response.items;
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        console.error('Load notifications error:', err);
      }
    });
  }

  onToggleOnlyUnread(event: MouseEvent): void {
    event.stopPropagation();
    this.onlyUnread = !this.onlyUnread;
    this.loadNotifications();
  }

  onOpen(notification: ListNotificationsQueryDto): void {
    if (!notification.isRead) {
      this.api.markRead(notification.id).subscribe({
        next: () => this.loadUnreadCount(),
        error: (err) => console.error('Mark notification read error:', err)
      });
    }

    this.router.navigate(['/admin/stock-items']);
  }

  onMarkAllRead(event: MouseEvent): void {
    event.stopPropagation();

    this.api.markAllRead().subscribe({
      next: () => {
        this.unreadCount = 0;
        this.loadNotifications();
      },
      error: (err) => console.error('Mark all notifications read error:', err)
    });
  }
}
