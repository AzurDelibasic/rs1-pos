import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';
import { StockUnitType } from '../stock-items/stock-items-api.model';

export enum NotificationType {
  LowStock = 1,
  NegativeStock = 2,
}

export class ListNotificationsRequest extends BasePagedQuery {
  onlyUnread?: boolean | null;
}

export interface ListNotificationsQueryDto {
  id: number;
  type: NotificationType;
  stockItemId: number | null;
  stockItemName: string | null;
  unit: StockUnitType | null;
  quantity: number;
  minQuantity: number;
  isRead: boolean;
  createdAtUtc: string;
}

export type ListNotificationsResponse = PageResult<ListNotificationsQueryDto>;
