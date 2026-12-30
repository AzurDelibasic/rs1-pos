import { Injectable } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { PaymentMethodType } from '../../../api-services/orders/orders-api.model';

export interface PaymentForm {
  currencyCode: FormControl<string>;
  method: FormControl<PaymentMethodType>;
  amount: FormControl<number | null>;
  receivedAmount: FormControl<number | null>;
}

@Injectable()
export class PaymentFormService {
  readonly amountMax = 1000000;

  createPaymentForm(currencyCode: string, amount: number): FormGroup<PaymentForm> {
    return new FormGroup<PaymentForm>({
      currencyCode: new FormControl(currencyCode, { nonNullable: true, validators: [Validators.required] }),
      method: new FormControl(PaymentMethodType.Cash, { nonNullable: true, validators: [Validators.required] }),
      amount: new FormControl<number | null>(amount, [
        Validators.required,
        Validators.min(0.01),
        Validators.max(this.amountMax)
      ]),
      receivedAmount: new FormControl<number | null>(amount, [
        Validators.required,
        Validators.min(0.01),
        Validators.max(this.amountMax)
      ])
    });
  }
}
