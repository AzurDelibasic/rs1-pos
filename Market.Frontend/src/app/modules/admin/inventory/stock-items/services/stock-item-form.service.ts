import { Injectable } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { GetStockItemByIdQueryDto, StockUnitType } from '../../../../../api-services/stock-items/stock-items-api.model';

export interface StockItemForm {
  name: FormControl<string>;
  unit: FormControl<StockUnitType>;
  quantity: FormControl<number>;
  minQuantity: FormControl<number>;
  allowNegative: FormControl<boolean>;
  isActive: FormControl<boolean>;
}

@Injectable()
export class StockItemFormService {
  readonly nameMaxLength = 100;
  readonly quantityMax = 1000000;

  createStockItemForm(stockItem?: GetStockItemByIdQueryDto): FormGroup<StockItemForm> {
    return new FormGroup<StockItemForm>({
      name: new FormControl(stockItem?.name ?? '', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.nameMaxLength)]
      }),
      unit: new FormControl(stockItem?.unit ?? StockUnitType.Piece, {
        nonNullable: true,
        validators: [Validators.required]
      }),
      quantity: new FormControl(stockItem?.quantity ?? 0, {
        nonNullable: true,
        validators: [Validators.required, Validators.min(0), Validators.max(this.quantityMax)]
      }),
      minQuantity: new FormControl(stockItem?.minQuantity ?? 0, {
        nonNullable: true,
        validators: [Validators.required, Validators.min(0), Validators.max(this.quantityMax)]
      }),
      allowNegative: new FormControl(stockItem?.allowNegative ?? false, { nonNullable: true }),
      isActive: new FormControl(stockItem?.isActive ?? true, { nonNullable: true })
    });
  }
}
