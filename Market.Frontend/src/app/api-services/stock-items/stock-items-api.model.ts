import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export enum StockUnitType {
  Piece = 1,
  Kilogram = 2,
  Liter = 3,
}

export enum StockMovementType {
  Initial = 1,
  Sale = 2,
  Waste = 3,
  RefundReturn = 4,
  Receipt = 5,
  Inventory = 6,
}

export const stockUnitKeys: Record<number, string> = {
  [StockUnitType.Piece]: 'STOCK_ITEMS.UNITS.PIECE',
  [StockUnitType.Kilogram]: 'STOCK_ITEMS.UNITS.KILOGRAM',
  [StockUnitType.Liter]: 'STOCK_ITEMS.UNITS.LITER',
};

export const stockMovementTypeKeys: Record<number, string> = {
  [StockMovementType.Initial]: 'STOCK_MOVEMENTS.TYPES.INITIAL',
  [StockMovementType.Sale]: 'STOCK_MOVEMENTS.TYPES.SALE',
  [StockMovementType.Waste]: 'STOCK_MOVEMENTS.TYPES.WASTE',
  [StockMovementType.RefundReturn]: 'STOCK_MOVEMENTS.TYPES.REFUND_RETURN',
  [StockMovementType.Receipt]: 'STOCK_MOVEMENTS.TYPES.RECEIPT',
  [StockMovementType.Inventory]: 'STOCK_MOVEMENTS.TYPES.INVENTORY',
};

export class ListStockItemsRequest extends BasePagedQuery {
  search?: string | null;
  unit?: StockUnitType | null;
  onlyActive?: boolean | null;
  onlyLowStock?: boolean | null;
}

export interface ListStockItemsQueryDto {
  id: number;
  name: string;
  unit: StockUnitType;
  quantity: number;
  minQuantity: number;
  allowNegative: boolean;
  isActive: boolean;
  isLowStock: boolean;
  recipeCount: number;
}

export type ListStockItemsResponse = PageResult<ListStockItemsQueryDto>;

export interface GetStockItemByIdQueryDto {
  id: number;
  name: string;
  unit: StockUnitType;
  quantity: number;
  minQuantity: number;
  allowNegative: boolean;
  isActive: boolean;
}

export interface CreateStockItemCommand {
  name: string;
  unit: StockUnitType;
  quantity: number;
  minQuantity: number;
  allowNegative: boolean;
  isActive: boolean;
}

export interface UpdateStockItemCommand {
  name: string;
  unit: StockUnitType;
  minQuantity: number;
  allowNegative: boolean;
  isActive: boolean;
}

export class ListStockMovementsRequest extends BasePagedQuery {
  type?: StockMovementType | null;
}

export interface ListStockMovementsQueryDto {
  id: number;
  type: StockMovementType;
  quantity: number;
  quantityAfter: number;
  orderId: number | null;
  orderReference: string | null;
  goodsReceiptId: number | null;
  goodsReceiptNumber: string | null;
  userName: string | null;
  note: string | null;
  occurredAtUtc: string;
}

export type ListStockMovementsResponse = PageResult<ListStockMovementsQueryDto>;
