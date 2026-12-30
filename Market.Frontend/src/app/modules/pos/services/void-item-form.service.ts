import { Injectable } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';

export interface VoidItemForm {
  quantity: FormControl<number | null>;
  reason: FormControl<string>;
  returnToStock: FormControl<boolean>;
}

@Injectable()
export class VoidItemFormService {
  readonly reasonMaxLength = 300;

  createVoidItemForm(maxQuantity: number): FormGroup<VoidItemForm> {
    return new FormGroup<VoidItemForm>({
      quantity: new FormControl<number | null>(maxQuantity, [
        Validators.required,
        Validators.min(0.001),
        Validators.max(maxQuantity)
      ]),
      reason: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.reasonMaxLength)]
      }),
      returnToStock: new FormControl(true, { nonNullable: true })
    });
  }
}
