import { ProductStationType } from '../products/products-api.models';

export enum PaymentMethodType {
  Cash = 1,
  Card = 2,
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
