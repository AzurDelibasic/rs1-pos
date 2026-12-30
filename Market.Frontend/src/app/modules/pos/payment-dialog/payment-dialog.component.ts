import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { FormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { OrdersApiService } from '../../../api-services/orders/orders-api.service';
import {
  AddOrderPaymentCommand,
  AddOrderPaymentCommandDto,
  PaymentMethodType
} from '../../../api-services/orders/orders-api.model';
import { CurrenciesApiService } from '../../../api-services/currencies/currencies-api.service';
import { ListCurrenciesQueryDto } from '../../../api-services/currencies/currencies-api.model';
import { ToasterService } from '../../../core/services/toaster.service';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { PaymentForm, PaymentFormService } from '../services/payment-form.service';

export interface PaymentDialogData {
  orderId: number;
  referenceNumber: string;
  totalAmount: number;
  paidAmount: number;
  remainingAmount: number;
}

@Component({
  selector: 'app-payment-dialog',
  standalone: false,
  templateUrl: './payment-dialog.component.html',
  styleUrl: './payment-dialog.component.scss',
  providers: [PaymentFormService]
})
export class PaymentDialogComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<PaymentDialogComponent>);
  protected data = inject<PaymentDialogData>(MAT_DIALOG_DATA);
  private api = inject(OrdersApiService);
  private currenciesApi = inject(CurrenciesApiService);
  protected formService = inject(PaymentFormService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  readonly PaymentMethodType = PaymentMethodType;
  readonly paymentCurrencyCodes = ['BAM', 'EUR'];

  form?: FormGroup<PaymentForm>;
  currencies: ListCurrenciesQueryDto[] = [];
  baseCurrency?: ListCurrenciesQueryDto;
  isLoading = false;
  errorMessage: string | null = null;

  ngOnInit(): void {
    this.isLoading = true;

    this.currenciesApi.list().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (currencies) => {
        this.currencies = currencies.filter(c => this.paymentCurrencyCodes.includes(c.code) && (c.isBase || c.rateToBase !== null));
        this.baseCurrency = this.currencies.find(c => c.isBase);
        const baseCode = this.baseCurrency?.code ?? 'BAM';
        this.form = this.formService.createPaymentForm(baseCode, this.data.remainingAmount);
        this.followAmountWithReceived(this.form);
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.toaster.error(this.translate.instant('POS.PAYMENT.ERROR_LOAD_CURRENCIES'));
        console.error('Load currencies error:', err);
        this.dialogRef.close(null);
      }
    });
  }

  private followAmountWithReceived(form: FormGroup<PaymentForm>): void {
    let previousAmount = form.controls.amount.value;

    form.controls.amount.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(amount => {
      const received = form.controls.receivedAmount.value;
      if (this.isCash && (received === previousAmount || (received ?? 0) < (amount ?? 0))) {
        form.controls.receivedAmount.setValue(amount, { emitEvent: false });
      }
      previousAmount = amount;
    });
  }

  get selectedCurrency(): ListCurrenciesQueryDto | undefined {
    return this.currencies.find(c => c.code === this.form?.controls.currencyCode.value);
  }

  get rate(): number {
    return this.selectedCurrency?.rateToBase ?? 1;
  }

  get isCash(): boolean {
    return this.form?.controls.method.value === PaymentMethodType.Cash;
  }

  private round(value: number, decimals = 2): number {
    const factor = Math.pow(10, decimals);
    return Math.round((value + Number.EPSILON) * factor) / factor;
  }

  remainingIn(currency: ListCurrenciesQueryDto | undefined): number {
    if (!currency) {
      return this.data.remainingAmount;
    }
    if (currency.isBase) {
      return this.data.remainingAmount;
    }
    return this.round(this.data.remainingAmount / (currency.rateToBase ?? 1), currency.decimalPlaces);
  }

  get amountInBase(): number {
    return this.round((this.form?.controls.amount.value ?? 0) * this.rate);
  }

  get remainingAfter(): number {
    const after = this.round(this.data.remainingAmount - this.amountInBase);
    return Math.abs(after) <= 0.01 ? 0 : after;
  }

  get changeInBase(): number {
    if (!this.form || !this.isCash) {
      return 0;
    }
    const received = this.form.controls.receivedAmount.value ?? 0;
    const amount = this.form.controls.amount.value ?? 0;
    return Math.max(0, this.round((received - amount) * this.rate));
  }

  get isReceivedTooLow(): boolean {
    if (!this.form || !this.isCash) {
      return false;
    }
    return (this.form.controls.receivedAmount.value ?? 0) < (this.form.controls.amount.value ?? 0);
  }

  get isAmountTooHigh(): boolean {
    return this.amountInBase > this.data.remainingAmount + 0.01;
  }

  get quickAmounts(): number[] {
    const amount = this.form?.controls.amount.value ?? 0;
    const steps = [5, 10, 20, 50, 100];
    const values = steps.map(step => Math.ceil(amount / step) * step).filter(v => v > amount);
    return [...new Set(values)].slice(0, 4);
  }

  onCurrencyChange(code: string): void {
    if (!this.form) {
      return;
    }
    const currency = this.currencies.find(c => c.code === code);
    const amount = this.remainingIn(currency);
    this.form.controls.amount.setValue(amount);
    this.form.controls.receivedAmount.setValue(amount);
  }

  onMethodChange(method: PaymentMethodType): void {
    if (!this.form) {
      return;
    }
    if (method === PaymentMethodType.Card) {
      this.form.controls.receivedAmount.disable();
    } else {
      this.form.controls.receivedAmount.enable();
      this.form.controls.receivedAmount.setValue(this.form.controls.amount.value);
    }
  }

  onPayRemaining(): void {
    if (!this.form) {
      return;
    }
    const amount = this.remainingIn(this.selectedCurrency);
    this.form.controls.amount.setValue(amount);
    if (this.isCash) {
      this.form.controls.receivedAmount.setValue(amount);
    }
  }

  onQuickReceived(value: number): void {
    this.form?.controls.receivedAmount.setValue(value);
  }

  onSubmit(): void {
    if (!this.form || this.isLoading) {
      return;
    }
    if (this.form.invalid || this.isReceivedTooLow || this.isAmountTooHigh) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const command: AddOrderPaymentCommand = {
      currencyCode: value.currencyCode,
      amount: value.amount!,
      receivedAmount: value.method === PaymentMethodType.Cash ? value.receivedAmount : null,
      method: value.method,
    };

    this.isLoading = true;
    this.errorMessage = null;

    this.api.addPayment(this.data.orderId, command).subscribe({
      next: (result: AddOrderPaymentCommandDto) => {
        this.dialogRef.close(result);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = applyServerErrors(this.form!, err);
        console.error('Add payment error:', err);
      }
    });
  }

  onCancel(): void {
    this.dialogRef.close(null);
  }
}
