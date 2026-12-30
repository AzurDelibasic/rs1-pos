import { Injectable } from '@angular/core';
import { AbstractControl, FormArray, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { GetGoodsReceiptByIdQueryDto, GetGoodsReceiptByIdQueryDtoItem } from '../../../../../api-services/goods-receipts/goods-receipts-api.model';
import { fromUtcDateIso } from '../../../../../core/forms/utc-date';

export interface GoodsReceiptItemForm {
  stockItemId: FormControl<number | null>;
  quantity: FormControl<number>;
  unitPrice: FormControl<number>;
}

export interface GoodsReceiptForm {
  supplierName: FormControl<string>;
  supplierDocumentNumber: FormControl<string>;
  receivedAt: FormControl<Date | null>;
  note: FormControl<string>;
  items: FormArray<FormGroup<GoodsReceiptItemForm>>;
}

@Injectable()
export class GoodsReceiptFormService {
  readonly supplierNameMaxLength = 100;
  readonly documentNumberMaxLength = 50;
  readonly noteMaxLength = 300;
  readonly maxItems = 100;
  readonly quantityMin = 0.001;
  readonly quantityMax = 100000;
  readonly unitPriceMax = 100000;

  createGoodsReceiptForm(receipt?: GetGoodsReceiptByIdQueryDto): FormGroup<GoodsReceiptForm> {
    const items = receipt?.items.map(item => this.createItemForm(item)) ?? [this.createItemForm()];

    return new FormGroup<GoodsReceiptForm>({
      supplierName: new FormControl(receipt?.supplierName ?? '', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.supplierNameMaxLength)]
      }),
      supplierDocumentNumber: new FormControl(receipt?.supplierDocumentNumber ?? '', {
        nonNullable: true,
        validators: [Validators.maxLength(this.documentNumberMaxLength)]
      }),
      receivedAt: new FormControl<Date | null>(receipt ? fromUtcDateIso(receipt.receivedAtUtc) : new Date(), {
        validators: [Validators.required]
      }),
      note: new FormControl(receipt?.note ?? '', {
        nonNullable: true,
        validators: [Validators.maxLength(this.noteMaxLength)]
      }),
      items: new FormArray<FormGroup<GoodsReceiptItemForm>>(items, {
        validators: [this.itemsValidator]
      })
    });
  }

  createItemForm(item?: GetGoodsReceiptByIdQueryDtoItem): FormGroup<GoodsReceiptItemForm> {
    return new FormGroup<GoodsReceiptItemForm>({
      stockItemId: new FormControl<number | null>(item?.stockItemId ?? null, {
        validators: [Validators.required]
      }),
      quantity: new FormControl(item?.quantity ?? 1, {
        nonNullable: true,
        validators: [Validators.required, Validators.min(this.quantityMin), Validators.max(this.quantityMax)]
      }),
      unitPrice: new FormControl(item?.unitPrice ?? 0, {
        nonNullable: true,
        validators: [Validators.required, Validators.min(0), Validators.max(this.unitPriceMax)]
      })
    });
  }

  private itemsValidator = (control: AbstractControl): ValidationErrors | null => {
    const items = (control as FormArray<FormGroup<GoodsReceiptItemForm>>).controls;

    if (items.length === 0) {
      return { itemsRequired: true };
    }

    if (items.length > this.maxItems) {
      return { tooManyItems: true };
    }

    const ids = items
      .map(item => item.controls.stockItemId.value)
      .filter((id): id is number => id !== null);

    return new Set(ids).size !== ids.length ? { duplicateStockItem: true } : null;
  };
}
