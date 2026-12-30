import { Injectable } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { PaymentMethodType } from '../../../api-services/orders/orders-api.model';

export interface RefundForm {
  currencyCode: FormControl<string>;
  method: FormControl<PaymentMethodType>;
  reason: FormControl<string>;
  returnToStock: FormControl<boolean>;
}

@Injectable()
export class RefundFormService {
  readonly reasonMaxLength = 300;

  createRefundForm(currencyCode: string): FormGroup<RefundForm> {
    return new FormGroup<RefundForm>({
      currencyCode: new FormControl(currencyCode, { nonNullable: true, validators: [Validators.required] }),
      method: new FormControl(PaymentMethodType.Cash, { nonNullable: true, validators: [Validators.required] }),
      reason: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.reasonMaxLength)]
      }),
      returnToStock: new FormControl(false, { nonNullable: true })
    });
  }
}
