import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin, of } from 'rxjs';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { TablesApiService } from '../../../api-services/tables/tables-api.service';
import { GetTableByIdQueryDto } from '../../../api-services/tables/tables-api.model';
import { ProductCategoriesApiService } from '../../../api-services/product-categories/product-categories-api.service';
import { ListProductCategoriesQueryDto } from '../../../api-services/product-categories/product-categories-api.model';
import { ProductsApiService } from '../../../api-services/products/products-api.service';
import {
  ListProductsQueryDto,
  ProductStationType
} from '../../../api-services/products/products-api.models';
import { ShiftsApiService } from '../../../api-services/shifts/shifts-api.service';
import { CurrentUserService } from '../../../core/services/auth/current-user.service';
import { ToasterService } from '../../../core/services/toaster.service';
import { allItemsPaging } from '../../../core/models/paging/paging-utils';

@Component({
  selector: 'app-table-order',
  standalone: false,
  templateUrl: './table-order.component.html',
  styleUrl: './table-order.component.scss',
})
export class TableOrderComponent extends BaseComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private tablesApi = inject(TablesApiService);
  private categoriesApi = inject(ProductCategoriesApiService);
  private productsApi = inject(ProductsApiService);
  private shiftsApi = inject(ShiftsApiService);
  private currentUser = inject(CurrentUserService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  readonly ProductStationType = ProductStationType;
  readonly isWaiter =
    this.currentUser.isEmployee() && !this.currentUser.isAdmin() && !this.currentUser.isManager();

  table?: GetTableByIdQueryDto;
  categories: ListProductCategoriesQueryDto[] = [];
  selectedCategoryId: number | null = null;
  private products: ListProductsQueryDto[] = [];

  ngOnInit(): void {
    const tableId = +this.route.snapshot.params['tableId'];
    this.loadData(tableId);
  }

  private loadData(tableId: number): void {
    this.startLoading();

    forkJoin({
      shift: this.isWaiter ? this.shiftsApi.getCurrent() : of(null),
      table: this.tablesApi.getById(tableId),
      categories: this.categoriesApi.list({ onlyEnabled: true, paging: allItemsPaging }),
      products: this.productsApi.list({ onlyActive: true, paging: allItemsPaging }),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ shift, table, categories, products }) => {
          if (this.isWaiter && !shift) {
            this.toaster.error(this.translate.instant('POS.TABLE_ORDER.NO_SHIFT'));
            this.router.navigate(['/pos/floor-plan']);
            return;
          }

          this.table = table;
          this.products = products.items.filter(p => p.currentPrice !== null);
          this.categories = categories.items.filter(c =>
            this.products.some(p => p.categoryId === c.id)
          );
          this.selectedCategoryId = null;
          this.stopLoading();
        },
        error: (err) => {
          this.stopLoading(this.translate.instant('POS.TABLE_ORDER.ERROR_LOAD'));
          console.error('Load table order error:', err);
        },
      });
  }

  get visibleProducts(): ListProductsQueryDto[] {
    if (this.selectedCategoryId === null) {
      return this.products;
    }
    return this.products.filter(p => p.categoryId === this.selectedCategoryId);
  }

  onSelectCategory(categoryId: number | null): void {
    this.selectedCategoryId = categoryId;
  }

  onBack(): void {
    this.router.navigate(['/pos/floor-plan']);
  }
}
