import { ProductStationType } from '../products/products-api.models';

export enum OrderItemStatusType {
  New = 1,
  Sent = 2,
  Cancelled = 3,
}

export interface GetTableOrderQueryDtoItem {
  id: number;
  productId: number;
  productName: string;
  station: ProductStationType;
  quantity: number;
  unitPrice: number;
  total: number;
  status: OrderItemStatusType;
  sentAtUtc: string | null;
  roundNumber: number | null;
}

export interface GetTableOrderQueryDto {
  id: number;
  referenceNumber: string;
  tableId: number;
  waiterUserId: number;
  waiterFullName: string;
  openedAtUtc: string;
  totalAmount: number;
  items: GetTableOrderQueryDtoItem[];
}

export interface AddOrderItemCommand {
  productId: number;
  quantity: number;
}

export interface UpdateOrderItemCommand {
  quantity: number;
}
