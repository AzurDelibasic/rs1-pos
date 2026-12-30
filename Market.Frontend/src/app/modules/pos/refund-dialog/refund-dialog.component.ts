import { Component, DestroyRef, inject, LOCALE_ID, OnInit } from '@angular/core';
import { formatNumber } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { FormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin } from 'rxjs';
import { filter } from 'rxjs/operators';
import { OrdersApiService } from '../../../api-services/orders/orders-api.service';
import {
  AddOrderRefundCommand,
  AddOrderRefundCommandDto,
  GetOrderByIdQueryDto,
  GetOrderByIdQueryDtoItem,
  OrderItemStatusType,
  PaymentMethodType
} from '../../../api-services/orders/orders-api.model';
import { CurrenciesApiService } from '../../../api-services/currencies/currencies-api.service';
import { ListCurrenciesQueryDto } from '../../../api-services/currencies/currencies-api.model';
import { ToasterService } from '../../../core/services/toaster.service';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { RefundForm, RefundFormService } from '../services/refund-form.service';

export interface RefundDialogData {
  orderId: number;
  referenceNumber: string;
}

export interface RefundLine {
  item: GetOrderByIdQueryDtoItem;
  available: number;
  quantity: number;
}

@Component({
  selector: 'app-refund-dialog',
  standalone: false,
  templateUrl: './refund-dialog.component.html',
  styleUrl: './refund-dialog.component.scss',
  providers: [RefundFormService]
})
export class RefundDialogComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<RefundDialogComponent>);
  protected data = inject<RefundDialogData>(MAT_DIALOG_DATA);
  private api = inject(OrdersApiService);
  private currenciesApi = inject(CurrenciesApiService);
  protected formService = inject(RefundFormService);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);
  private locale = inject(LOCALE_ID);

  readonly PaymentMethodType = PaymentMethodType;
  readonly OrderItemStatusType = OrderItemStatusType;
  readonly refundCurrencyCodes = ['BAM', 'EUR'];

  form?: FormGroup<RefundForm>;
  order?: GetOrderByIdQueryDto;
  lines: RefundLine[] = [];
  currencies: ListCurrenciesQueryDto[] = [];
  baseCurrency?: ListCurrenciesQueryDto;
  isLoading = false;
  errorMessage: string | null = null;

  ngOnInit(): void {
    this.isLoading = true;

    forkJoin({
      order: this.api.getById(this.data.orderId),
      currencies: this.currenciesApi.list(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ order, currencies }) => {
          this.order = order;
          this.currencies = currencies.filter(c => this.refundCurrencyCodes.includes(c.code) && (c.isBase || c.rateToBase !== null));
          this.baseCurrency = this.currencies.find(c => c.isBase);
          this.lines = order.items
            .filter(i => i.status === OrderItemStatusType.Sent)
            .map(item => ({ item, available: item.quantity - item.refundedQuantity, quantity: 0 }));
          this.form = this.formService.createRefundForm(this.baseCurrency?.code ?? 'BAM');
          this.isLoading = false;
        },
        error: (err) => {
          this.isLoading = false;
          this.toaster.error(this.translate.instant('POS.REFUND.ERROR_LOAD'));
          console.error('Load refund data error:', err);
          this.dialogRef.close(null);
        }
      });
  }

  get cancelledItems(): GetOrderByIdQueryDtoItem[] {
    return this.order?.items.filter(i => i.status === OrderItemStatusType.Cancelled) ?? [];
  }

  get hasAvailable(): boolean {
    return this.lines.some(l => l.available > 0);
  }

  get selectedCurrency(): ListCurrenciesQueryDto | undefined {
    return this.currencies.find(c => c.code === this.form?.controls.currencyCode.value);
  }

  get rate(): number {
    return this.selectedCurrency?.rateToBase ?? 1;
  }

  private round(value: number, decimals = 2): number {
    const factor = Math.pow(10, decimals);
    return Math.round((value + Number.EPSILON) * factor) / factor;
  }

  lineTotal(line: RefundLine): number {
    return this.round(line.quantity * line.item.unitPrice);
  }

  get totalInBase(): number {
    return this.round(this.lines.reduce((sum, l) => sum + this.lineTotal(l), 0));
  }

  get totalInCurrency(): number {
    if (!this.selectedCurrency || this.selectedCurrency.isBase) {
      return this.totalInBase;
    }
    return this.round(this.totalInBase / this.rate, this.selectedCurrency.decimalPlaces);
  }

  get hasSelection(): boolean {
    return this.lines.some(l => l.quantity > 0);
  }

  onIncrease(line: RefundLine): void {
    line.quantity = Math.min(line.available, line.quantity + 1);
  }

  onDecrease(line: RefundLine): void {
    line.quantity = Math.max(0, line.quantity - 1);
  }

  onAll(line: RefundLine): void {
    line.quantity = line.available;
  }

  onSelectAll(): void {
    this.lines.forEach(l => (l.quantity = l.available));
  }

  onSubmit(): void {
    if (!this.form || this.isLoading) {
      return;
    }
    if (this.form.invalid || !this.hasSelection) {
      this.form.markAllAsTouched();
      if (!this.hasSelection) {
        this.errorMessage = this.translate.instant('POS.REFUND.SELECT_ITEMS');
      }
      return;
    }

    this.dialogHelper
      .confirm('POS.REFUND.CONFIRM_TITLE', 'POS.REFUND.CONFIRM_MESSAGE', {
        amount: formatNumber(this.totalInCurrency, this.locale, '1.2-2'),
        symbol: this.selectedCurrency?.symbol,
        reference: this.data.referenceNumber,
      }, 'undo')
      .pipe(filter(result => result?.button === DialogButton.YES))
      .subscribe(() => this.saveRefund());
  }

  private saveRefund(): void {
    if (!this.form) {
      return;
    }

    const value = this.form.getRawValue();
    const command: AddOrderRefundCommand = {
      currencyCode: value.currencyCode,
      method: value.method,
      reason: value.reason.trim(),
      returnToStock: value.returnToStock,
      items: this.lines
        .filter(l => l.quantity > 0)
        .map(l => ({ orderItemId: l.item.id, quantity: l.quantity })),
    };

    this.isLoading = true;
    this.errorMessage = null;

    this.api.addRefund(this.data.orderId, command).subscribe({
      next: (result: AddOrderRefundCommandDto) => {
        this.dialogRef.close(result);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = applyServerErrors(this.form!, err);
        console.error('Add refund error:', err);
      }
    });
  }

  onCancel(): void {
    this.dialogRef.close(null);
  }
}
