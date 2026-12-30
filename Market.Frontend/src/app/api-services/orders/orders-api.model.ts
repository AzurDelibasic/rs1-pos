import { ProductStationType } from '../products/products-api.models';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export enum PaymentMethodType {
  Cash = 1,
  Card = 2,
}

export enum OrderStatusType {
  Open = 1,
  Paid = 2,
  Cancelled = 3,
}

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
  cancelReason: string | null;
}

export interface GetTableOrderQueryDto {
  id: number;
  referenceNumber: string;
  tableId: number;
  waiterUserId: number;
  waiterFullName: string;
  openedAtUtc: string;
  totalAmount: number;
  paidAmount: number;
  remainingAmount: number;
  items: GetTableOrderQueryDtoItem[];
  payments: GetTableOrderQueryDtoPayment[];
}

export interface GetTableOrderQueryDtoPayment {
  id: number;
  currencyCode: string;
  currencySymbol: string;
  amount: number;
  exchangeRate: number;
  amountInBase: number;
  receivedAmount: number;
  changeAmount: number;
  method: PaymentMethodType;
  paidAtUtc: string;
}

export interface AddOrderPaymentCommand {
  currencyCode: string;
  amount: number;
  receivedAmount: number | null;
  method: PaymentMethodType;
}

export interface AddOrderPaymentCommandDto {
  paymentId: number;
  amountInBase: number;
  exchangeRate: number;
  changeAmount: number;
  remainingAmount: number;
  isOrderPaid: boolean;
}

export interface AddOrderItemCommand {
  productId: number;
  quantity: number;
}

export interface UpdateOrderItemCommand {
  quantity: number;
}

export interface VoidOrderItemCommand {
  quantity: number;
  reason: string;
  returnToStock: boolean;
}

export interface VoidOrderItemCommandDto {
  voidedAmount: number;
  totalAmount: number;
  isOrderCancelled: boolean;
}

export interface AddOrderRefundCommandItem {
  orderItemId: number;
  quantity: number;
}

export interface AddOrderRefundCommand {
  currencyCode: string;
  method: PaymentMethodType;
  reason: string;
  returnToStock: boolean;
  items: AddOrderRefundCommandItem[];
}

export interface AddOrderRefundCommandDto {
  refundId: number;
  amountInBase: number;
  amount: number;
  currencySymbol: string;
  exchangeRate: number;
  isFullyRefunded: boolean;
}

export class ListReceiptsRequest extends BasePagedQuery {
  search?: string | null;
  dateFromUtc?: string | null;
  dateToUtc?: string | null;
  onlyWithRefunds?: boolean | null;
}

export interface ListReceiptsQueryDto {
  id: number;
  referenceNumber: string;
  tableLabel: string;
  waiterFullName: string;
  closedAtUtc: string;
  totalAmount: number;
  refundedAmount: number;
}

export type ListReceiptsResponse = PageResult<ListReceiptsQueryDto>;

export interface GetOrderByIdQueryDtoItem {
  id: number;
  productName: string;
  quantity: number;
  unitPrice: number;
  total: number;
  status: OrderItemStatusType;
  cancelReason: string | null;
  refundedQuantity: number;
}

export interface GetOrderByIdQueryDtoPayment {
  id: number;
  currencySymbol: string;
  amount: number;
  exchangeRate: number;
  amountInBase: number;
  method: PaymentMethodType;
  paidAtUtc: string;
}

export interface GetOrderByIdQueryDtoRefund {
  id: number;
  currencySymbol: string;
  amount: number;
  exchangeRate: number;
  amountInBase: number;
  method: PaymentMethodType;
  reason: string;
  returnToStock: boolean;
  refundedByFullName: string;
  refundedAtUtc: string;
}

export interface GetOrderByIdQueryDto {
  id: number;
  referenceNumber: string;
  tableLabel: string;
  waiterUserId: number;
  waiterFullName: string;
  openedAtUtc: string;
  closedAtUtc: string | null;
  status: OrderStatusType;
  totalAmount: number;
  paidAmount: number;
  refundedAmount: number;
  items: GetOrderByIdQueryDtoItem[];
  payments: GetOrderByIdQueryDtoPayment[];
  refunds: GetOrderByIdQueryDtoRefund[];
}
