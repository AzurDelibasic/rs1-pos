import { Component, DestroyRef, inject, LOCALE_ID, OnInit } from '@angular/core';
import { formatNumber } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { HttpErrorResponse } from '@angular/common/http';
import { forkJoin, Observable, of } from 'rxjs';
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
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { OrdersApiService } from '../../../api-services/orders/orders-api.service';
import { PaymentDialogComponent, PaymentDialogData } from '../payment-dialog/payment-dialog.component';
import { VoidItemDialogComponent, VoidItemDialogData } from '../void-item-dialog/void-item-dialog.component';
import {
  GetTableOrderQueryDto,
  AddOrderPaymentCommandDto,
  GetTableOrderQueryDtoItem,
  OrderItemStatusType,
  PaymentMethodType,
  VoidOrderItemCommandDto
} from '../../../api-services/orders/orders-api.model';

export interface OrderRound {
  number: number | null;
  sentAtUtc: string | null;
  items: GetTableOrderQueryDtoItem[];
  total: number;
}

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
  private ordersApi = inject(OrdersApiService);
  private currentUser = inject(CurrentUserService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);
  private dialog = inject(MatDialog);
  private locale = inject(LOCALE_ID);

  readonly ProductStationType = ProductStationType;
  readonly OrderItemStatusType = OrderItemStatusType;
  readonly PaymentMethodType = PaymentMethodType;
  readonly isWaiter =
    this.currentUser.isEmployee() && !this.currentUser.isAdmin() && !this.currentUser.isManager();

  table?: GetTableByIdQueryDto;
  categories: ListProductCategoriesQueryDto[] = [];
  selectedCategoryId: number | null = null;
  private products: ListProductsQueryDto[] = [];
  private tableId = 0;
  order: GetTableOrderQueryDto | null = null;
  expandedRounds = new Set<number>();
  isBusy = false;

  ngOnInit(): void {
    this.tableId = +this.route.snapshot.params['tableId'];
    this.loadData(this.tableId);
  }

  private loadData(tableId: number): void {
    this.startLoading();

    forkJoin({
      shift: this.isWaiter ? this.shiftsApi.getCurrent() : of(null),
      table: this.tablesApi.getById(tableId),
      categories: this.categoriesApi.list({ onlyEnabled: true, paging: allItemsPaging }),
      products: this.productsApi.list({ onlyActive: true, paging: allItemsPaging }),
      order: this.ordersApi.getByTable(tableId),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ shift, table, categories, products, order }) => {
          if (this.isWaiter && !shift) {
            this.toaster.error(this.translate.instant('POS.TABLE_ORDER.NO_SHIFT'));
            this.router.navigate(['/pos/floor-plan']);
            return;
          }

          this.table = table;
          this.order = order;
          this.products = products.items.filter(p => p.currentPrice !== null);
          this.categories = categories.items.filter(c =>
            this.products.some(p => p.categoryId === c.id)
          );
          this.selectedCategoryId = null;
          this.stopLoading();
        },
        error: (err: HttpErrorResponse) => {
          if (err.status === 403) {
            this.toaster.error(getErrorMessage(err));
            this.router.navigate(['/pos/floor-plan']);
            return;
          }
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

  get rounds(): OrderRound[] {
    if (!this.order) {
      return [];
    }

    const sent = this.order.items.filter(i => i.status !== OrderItemStatusType.New && i.roundNumber !== null);
    const numbers = [...new Set(sent.map(i => i.roundNumber as number))].sort((a, b) => a - b);

    const rounds: OrderRound[] = numbers.map(number => {
      const items = sent.filter(i => i.roundNumber === number);
      const active = items.filter(i => i.status !== OrderItemStatusType.Cancelled);
      return { number, sentAtUtc: items[0].sentAtUtc, items, total: active.reduce((sum, i) => sum + i.total, 0) };
    });

    const newItems = this.order.items.filter(i => i.status === OrderItemStatusType.New);
    if (newItems.length > 0) {
      rounds.push({ number: null, sentAtUtc: null, items: newItems, total: newItems.reduce((sum, i) => sum + i.total, 0) });
    }

    return rounds;
  }

  isExpanded(round: OrderRound): boolean {
    return round.number === null || this.expandedRounds.has(round.number);
  }

  onToggleRound(round: OrderRound): void {
    if (round.number === null) {
      return;
    }
    if (this.expandedRounds.has(round.number)) {
      this.expandedRounds.delete(round.number);
    } else {
      this.expandedRounds.add(round.number);
    }
  }

  roundCode(round: OrderRound): string {
    return `${this.order?.referenceNumber}/${round.number}`;
  }

  itemsCount(round: OrderRound): number {
    return round.items
      .filter(i => i.status !== OrderItemStatusType.Cancelled)
      .reduce((sum, i) => sum + i.quantity, 0);
  }

  get activeItemsCount(): number {
    return this.order?.items.filter(i => i.status !== OrderItemStatusType.Cancelled).length ?? 0;
  }

  get canPay(): boolean {
    return !!this.order && this.activeItemsCount > 0 && this.newItemsCount === 0;
  }

  onVoid(item: GetTableOrderQueryDtoItem): void {
    if (!this.order) {
      return;
    }

    const data: VoidItemDialogData = {
      orderId: this.order.id,
      referenceNumber: this.order.referenceNumber,
      item,
    };

    const dialogRef = this.dialog.open(VoidItemDialogComponent, {
      width: '520px',
      maxWidth: '95vw',
      panelClass: 'void-item-dialog',
      autoFocus: false,
      disableClose: false,
      data,
    });

    dialogRef.afterClosed().subscribe((result: VoidOrderItemCommandDto | null) => {
      if (!result) {
        return;
      }

      if (result.isOrderCancelled) {
        this.toaster.success(this.translate.instant('POS.TABLE_ORDER.VOID_ORDER_CANCELLED'));
        this.router.navigate(['/pos/floor-plan']);
        return;
      }

      this.toaster.success(this.translate.instant('POS.TABLE_ORDER.VOID_SUCCESS', {
        amount: formatNumber(result.voidedAmount, this.locale, '1.2-2'),
        total: formatNumber(result.totalAmount, this.locale, '1.2-2'),
      }));
      this.reloadOrder();
    });
  }

  onPay(): void {
    if (!this.order) {
      return;
    }

    const data: PaymentDialogData = {
      orderId: this.order.id,
      referenceNumber: this.order.referenceNumber,
      totalAmount: this.order.totalAmount,
      paidAmount: this.order.paidAmount,
      remainingAmount: this.order.remainingAmount,
    };

    const dialogRef = this.dialog.open(PaymentDialogComponent, {
      width: '620px',
      maxWidth: '95vw',
      panelClass: 'payment-dialog',
      autoFocus: true,
      disableClose: false,
      data,
    });

    dialogRef.afterClosed().subscribe((result: AddOrderPaymentCommandDto | null) => {
      if (!result) {
        return;
      }

      if (result.isOrderPaid) {
        this.toaster.success(this.translate.instant('POS.PAYMENT.SUCCESS_PAID', {
          change: formatNumber(result.changeAmount, this.locale, '1.2-2'),
        }));
        this.router.navigate(['/pos/floor-plan']);
        return;
      }

      this.toaster.success(this.translate.instant('POS.PAYMENT.SUCCESS_PARTIAL', {
        remaining: formatNumber(result.remainingAmount, this.locale, '1.2-2'),
      }));
      this.reloadOrder();
    });
  }

  get newItemsCount(): number {
    return this.order?.items.filter(i => i.status === OrderItemStatusType.New).length ?? 0;
  }

  onAddProduct(product: ListProductsQueryDto): void {
    this.runOrderAction(this.ordersApi.addItem(this.tableId, { productId: product.id, quantity: 1 }));
  }

  onIncrease(item: GetTableOrderQueryDtoItem): void {
    if (!this.order) {
      return;
    }
    this.runOrderAction(this.ordersApi.updateItem(this.order.id, item.id, { quantity: item.quantity + 1 }));
  }

  onDecrease(item: GetTableOrderQueryDtoItem): void {
    if (!this.order) {
      return;
    }
    if (item.quantity <= 1) {
      this.onRemove(item);
      return;
    }
    this.runOrderAction(this.ordersApi.updateItem(this.order.id, item.id, { quantity: item.quantity - 1 }));
  }

  onRemove(item: GetTableOrderQueryDtoItem): void {
    if (!this.order) {
      return;
    }
    this.runOrderAction(this.ordersApi.removeItem(this.order.id, item.id));
  }

  onSend(): void {
    if (!this.order) {
      return;
    }
    this.runOrderAction(this.ordersApi.send(this.order.id), 'POS.TABLE_ORDER.SENT_SUCCESS');
  }

  private runOrderAction(action: Observable<unknown>, successKey?: string): void {
    if (this.isBusy) {
      return;
    }
    this.isBusy = true;

    action.subscribe({
      next: () => {
        if (successKey) {
          this.toaster.success(this.translate.instant(successKey));
        }
        this.reloadOrder();
      },
      error: (err: HttpErrorResponse) => {
        this.isBusy = false;
        this.toaster.error(getErrorMessage(err));
        console.error('Order action error:', err);
        this.reloadOrder();
      },
    });
  }

  private reloadOrder(): void {
    this.ordersApi.getByTable(this.tableId).subscribe({
      next: (order) => {
        this.order = order;
        this.isBusy = false;
      },
      error: (err: HttpErrorResponse) => {
        this.isBusy = false;
        console.error('Reload order error:', err);
      },
    });
  }
}
