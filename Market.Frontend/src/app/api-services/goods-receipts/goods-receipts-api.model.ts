import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';
import { StockUnitType } from '../stock-items/stock-items-api.model';

export enum GoodsReceiptStatus {
  Draft = 1,
  Posted = 2,
}

export const goodsReceiptStatusKeys: Record<number, string> = {
  [GoodsReceiptStatus.Draft]: 'GOODS_RECEIPTS.STATUSES.DRAFT',
  [GoodsReceiptStatus.Posted]: 'GOODS_RECEIPTS.STATUSES.POSTED',
};

export class ListGoodsReceiptsRequest extends BasePagedQuery {
  search?: string | null;
  status?: GoodsReceiptStatus | null;
  stockItemId?: number | null;
  dateFromUtc?: string | null;
  dateToUtc?: string | null;
}

export interface ListGoodsReceiptsQueryDto {
  id: number;
  number: string;
  supplierName: string;
  supplierDocumentNumber: string | null;
  receivedAtUtc: string;
  status: GoodsReceiptStatus;
  itemCount: number;
  totalAmount: number;
  createdByName: string | null;
  postedAtUtc: string | null;
}

export type ListGoodsReceiptsResponse = PageResult<ListGoodsReceiptsQueryDto>;

export interface GetGoodsReceiptByIdQueryDtoItem {
  id: number;
  stockItemId: number;
  stockItemName: string;
  unit: StockUnitType;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
}

export interface GetGoodsReceiptByIdQueryDto {
  id: number;
  number: string;
  supplierName: string;
  supplierDocumentNumber: string | null;
  receivedAtUtc: string;
  note: string | null;
  status: GoodsReceiptStatus;
  totalAmount: number;
  createdByName: string | null;
  postedAtUtc: string | null;
  postedByName: string | null;
  items: GetGoodsReceiptByIdQueryDtoItem[];
}

export interface GoodsReceiptCommandItem {
  stockItemId: number;
  quantity: number;
  unitPrice: number;
}

export interface CreateGoodsReceiptCommand {
  supplierName: string;
  supplierDocumentNumber: string | null;
  receivedAtUtc: string;
  note: string | null;
  items: GoodsReceiptCommandItem[];
}

export interface UpdateGoodsReceiptCommand {
  supplierName: string;
  supplierDocumentNumber: string | null;
  receivedAtUtc: string;
  note: string | null;
  items: GoodsReceiptCommandItem[];
}
