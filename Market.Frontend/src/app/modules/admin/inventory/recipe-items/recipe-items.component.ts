import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { RecipeItemsApiService } from '../../../../api-services/recipe-items/recipe-items-api.service';
import {
  ListRecipeItemsQueryDto,
  ListRecipeItemsRequest
} from '../../../../api-services/recipe-items/recipe-items-api.model';
import { ProductsApiService } from '../../../../api-services/products/products-api.service';
import { ListProductsQueryDto } from '../../../../api-services/products/products-api.models';
import { ProductCategoriesApiService } from '../../../../api-services/product-categories/product-categories-api.service';
import { ListProductCategoriesQueryDto } from '../../../../api-services/product-categories/product-categories-api.model';
import { StockItemsApiService } from '../../../../api-services/stock-items/stock-items-api.service';
import { ListStockItemsQueryDto, stockUnitKeys } from '../../../../api-services/stock-items/stock-items-api.model';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { allItemsPaging } from '../../../../core/models/paging/paging-utils';
import { RecipeItemUpsertComponent } from './recipe-item-upsert/recipe-item-upsert.component';

@Component({
  selector: 'app-recipe-items',
  standalone: false,
  templateUrl: './recipe-items.component.html',
  styleUrl: './recipe-items.component.scss',
})
export class RecipeItemsComponent
  extends BaseListPagedComponent<ListRecipeItemsQueryDto, ListRecipeItemsRequest>
  implements OnInit
{
  private api = inject(RecipeItemsApiService);
  private productsApi = inject(ProductsApiService);
  private categoriesApi = inject(ProductCategoriesApiService);
  private stockItemsApi = inject(StockItemsApiService);
  private dialog = inject(MatDialog);
  private toaster = inject(ToasterService);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  displayedColumns: string[] = ['productName', 'stockItemName', 'quantity', 'actions'];
  products: ListProductsQueryDto[] = [];
  categories: ListProductCategoriesQueryDto[] = [];
  stockItems: ListStockItemsQueryDto[] = [];
  unitKeys = stockUnitKeys;

  constructor() {
    super();
    this.request = new ListRecipeItemsRequest();
  }

  ngOnInit(): void {
    this.loadLookups();
    this.initList();
  }

  private loadLookups(): void {
    this.productsApi
      .list({ paging: allItemsPaging })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => this.products = response.items,
        error: (err) => {
          this.toaster.error(this.translate.instant('RECIPE_ITEMS.DIALOGS.ERROR_LOAD_PRODUCTS'));
          console.error('Load products error:', err);
        }
      });

    this.categoriesApi
      .list({ paging: allItemsPaging })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => this.categories = response.items,
        error: (err) => console.error('Load categories error:', err)
      });

    this.stockItemsApi
      .list({ paging: allItemsPaging })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => this.stockItems = response.items,
        error: (err) => {
          this.toaster.error(this.translate.instant('RECIPE_ITEMS.DIALOGS.ERROR_LOAD_STOCK_ITEMS'));
          console.error('Load stock items error:', err);
        }
      });
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('RECIPE_ITEMS.DIALOGS.ERROR_LOAD_LIST'));
        console.error('Load recipe items error:', err);
      },
    });
  }

  onSearchChange(searchTerm: string): void {
    this.request.search = searchTerm;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onProductFilterChange(productId: number | null): void {
    this.request.productId = productId;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onCategoryFilterChange(categoryId: number | null): void {
    this.request.categoryId = categoryId;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onStockItemFilterChange(stockItemId: number | null): void {
    this.request.stockItemId = stockItemId;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onCreate(): void {
    const dialogRef = this.dialog.open(RecipeItemUpsertComponent, {
      width: '520px',
      maxWidth: '90vw',
      panelClass: 'recipe-item-dialog',
      autoFocus: true,
      disableClose: false,
      data: {
        mode: 'create',
        productId: this.request.productId ?? null,
      },
    });

    dialogRef.afterClosed().subscribe((success: boolean) => {
      if (success) {
        this.dialogHelper.recipeItem.showCreateSuccess().subscribe();
        this.loadPagedData();
      }
    });
  }

  onEdit(recipeItem: ListRecipeItemsQueryDto): void {
    const dialogRef = this.dialog.open(RecipeItemUpsertComponent, {
      width: '520px',
      maxWidth: '90vw',
      panelClass: 'recipe-item-dialog',
      autoFocus: true,
      disableClose: false,
      data: {
        mode: 'edit',
        recipeItemId: recipeItem.id,
      },
    });

    dialogRef.afterClosed().subscribe((success: boolean) => {
      if (success) {
        this.dialogHelper.recipeItem.showUpdateSuccess().subscribe();
        this.loadPagedData();
      }
    });
  }

  onDelete(recipeItem: ListRecipeItemsQueryDto): void {
    this.dialogHelper.recipeItem.confirmDelete(`${recipeItem.productName} – ${recipeItem.stockItemName}`).subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(recipeItem);
      }
    });
  }

  private performDelete(recipeItem: ListRecipeItemsQueryDto): void {
    this.startLoading();

    this.api.delete(recipeItem.id).subscribe({
      next: () => {
        this.dialogHelper.recipeItem.showDeleteSuccess().subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();

        this.dialogHelper.showError(
          'DIALOGS.TITLES.ERROR',
          'RECIPE_ITEMS.DIALOGS.ERROR_DELETE'
        ).subscribe();

        console.error('Delete recipe item error:', err);
      },
    });
  }
}
