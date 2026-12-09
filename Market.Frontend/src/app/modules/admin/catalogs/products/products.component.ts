// products.component.ts

import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import {
  ListProductsRequest,
  ListProductsQueryDto,
  ProductStationType
} from '../../../../api-services/products/products-api.models';
import { MatDialog } from '@angular/material/dialog';
import {
  ProductPriceDialogComponent,
  ProductPriceDialogData
} from './product-price-dialog/product-price-dialog.component';
import { ProductsApiService } from '../../../../api-services/products/products-api.service';
import { ProductCategoriesApiService } from '../../../../api-services/product-categories/product-categories-api.service';
import { ListProductCategoriesQueryDto } from '../../../../api-services/product-categories/product-categories-api.model';
import { allItemsPaging } from '../../../../core/models/paging/paging-utils';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';

@Component({
  selector: 'app-products',
  standalone: false,
  templateUrl: './products.component.html',
  styleUrl: './products.component.scss'
})
export class ProductsComponent
  extends BaseListPagedComponent<ListProductsQueryDto, ListProductsRequest>
  implements OnInit {

  private api = inject(ProductsApiService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);
  private dialog = inject(MatDialog);
  private categoriesApi = inject(ProductCategoriesApiService);
  private destroyRef = inject(DestroyRef);

  categories: ListProductCategoriesQueryDto[] = [];

  displayedColumns: string[] = [
    'image',
    'name',
    'categoryName',
    'station',
    'currentPrice',
    'isEnabled',
    'actions'
  ];

  readonly stations = [
    { value: ProductStationType.Bar, key: 'PRODUCTS.STATION.BAR' },
    { value: ProductStationType.Kitchen, key: 'PRODUCTS.STATION.KITCHEN' },
  ];

  constructor() {
    super();
    this.request = new ListProductsRequest();
  }

  ngOnInit(): void {
    this.loadCategories();
    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('PRODUCTS.DIALOGS.ERROR_LOAD_LIST'));
        console.error('Load products error:', err);
      }
    });
  }

  // === UI Actions ===

  onCreate(): void {
    this.router.navigate(['/admin/products/add']);
  }

  onEdit(product: ListProductsQueryDto): void {
    this.router.navigate(['/admin/products', product.id, 'edit']);
  }

  onDelete(product: ListProductsQueryDto): void {
    this.dialogHelper.product.confirmDelete(product.name).subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(product);
      }
    });
  }

  private performDelete(product: ListProductsQueryDto): void {
    this.startLoading();

    this.api.delete(product.id).subscribe({
      next: () => {
        this.dialogHelper.product.showDeleteSuccess().subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();

        this.dialogHelper.showError(
          'DIALOGS.TITLES.ERROR',
          'PRODUCTS.DIALOGS.ERROR_DELETE'
        ).subscribe();

        console.error('Delete product error:', err);
      }
    });
  }

  onSearch(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  private loadCategories(): void {
    this.categoriesApi
      .list({ paging: allItemsPaging })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.categories = response.items;
        },
        error: (err) => {
          this.toaster.error(this.translate.instant('PRODUCTS.DIALOGS.ERROR_LOAD_CATEGORIES'));
          console.error('Load categories error:', err);
        }
      });
  }

  onCategoryFilterChange(categoryId: number | null): void {
    this.request.categoryId = categoryId;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onStationFilterChange(station: ProductStationType | null): void {
    this.request.station = station;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  stationKey(station: ProductStationType): string {
    return this.stations.find(s => s.value === station)?.key ?? '';
  }

  onPrices(product: ListProductsQueryDto): void {
    const data: ProductPriceDialogData = {
      productId: product.id,
      productName: product.name,
    };

    const dialogRef = this.dialog.open(ProductPriceDialogComponent, {
      width: '640px',
      maxWidth: '95vw',
      panelClass: 'product-price-dialog',
      autoFocus: true,
      disableClose: false,
      data,
    });

    dialogRef.afterClosed().subscribe((changed: boolean) => {
      if (changed) {
        this.loadPagedData();
      }
    });
  }
}
