import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';
import { StockUnitType } from '../stock-items/stock-items-api.model';

export class ListRecipeItemsRequest extends BasePagedQuery {
  search?: string | null;
  productId?: number | null;
  stockItemId?: number | null;
  categoryId?: number | null;
}

export interface ListRecipeItemsQueryDto {
  id: number;
  productId: number;
  productName: string;
  categoryName: string;
  stockItemId: number;
  stockItemName: string;
  unit: StockUnitType;
  quantity: number;
}

export type ListRecipeItemsResponse = PageResult<ListRecipeItemsQueryDto>;

export interface GetRecipeItemByIdQueryDto {
  id: number;
  productId: number;
  productName: string;
  stockItemId: number;
  stockItemName: string;
  unit: StockUnitType;
  quantity: number;
}

export interface CreateRecipeItemCommand {
  productId: number;
  stockItemId: number;
  quantity: number;
}

export interface UpdateRecipeItemCommand {
  productId: number;
  stockItemId: number;
  quantity: number;
}
