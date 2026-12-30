import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { FormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { GoodsReceiptsApiService } from '../../../../../api-services/goods-receipts/goods-receipts-api.service';
import {
  CreateGoodsReceiptCommand,
  GetGoodsReceiptByIdQueryDto,
  GoodsReceiptCommandItem,
  UpdateGoodsReceiptCommand
} from '../../../../../api-services/goods-receipts/goods-receipts-api.model';
import { StockItemsApiService } from '../../../../../api-services/stock-items/stock-items-api.service';
import { ListStockItemsQueryDto, stockUnitKeys } from '../../../../../api-services/stock-items/stock-items-api.model';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { GoodsReceiptForm, GoodsReceiptFormService } from '../services/goods-receipt-form.service';
import { applyServerErrors } from '../../../../../core/forms/server-errors';
import { allItemsPaging } from '../../../../../core/models/paging/paging-utils';
import { toUtcDateIso } from '../../../../../core/forms/utc-date';

export interface GoodsReceiptDialogData {
  mode: 'create' | 'edit';
  goodsReceiptId?: number;
}

@Component({
  selector: 'app-goods-receipt-upsert',
  standalone: false,
  templateUrl: './goods-receipt-upsert.component.html',
  styleUrl: './goods-receipt-upsert.component.scss',
  providers: [GoodsReceiptFormService]
})
export class GoodsReceiptUpsertComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<GoodsReceiptUpsertComponent>);
  private data = inject<GoodsReceiptDialogData>(MAT_DIALOG_DATA);
  private api = inject(GoodsReceiptsApiService);
  private stockItemsApi = inject(StockItemsApiService);
  protected formService = inject(GoodsReceiptFormService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  form?: FormGroup<GoodsReceiptForm>;
  isLoading = false;
  errorMessage: string | null = null;
  isEditMode = false;
  receiptNumber = '';
  stockItems: ListStockItemsQueryDto[] = [];
  unitKeys = stockUnitKeys;
  maxDate = new Date();

  ngOnInit(): void {
    this.isEditMode = this.data.mode === 'edit';
    this.loadStockItems();

    if (this.isEditMode && this.data.goodsReceiptId) {
      this.loadGoodsReceipt(this.data.goodsReceiptId);
    } else {
      this.form = this.formService.createGoodsReceiptForm();
    }
  }

  private loadStockItems(): void {
    this.stockItemsApi
      .list({ onlyActive: true, paging: allItemsPaging })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => this.stockItems = response.items,
        error: (err) => console.error('Load stock items error:', err)
      });
  }

  private loadGoodsReceipt(id: number): void {
    this.isLoading = true;

    this.api.getById(id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (receipt: GetGoodsReceiptByIdQueryDto) => {
        this.receiptNumber = receipt.number;
        this.form = this.formService.createGoodsReceiptForm(receipt);
        this.isLoading = false;
      },
      error: (err) => {
        this.toaster.error(this.translate.instant('GOODS_RECEIPTS.DIALOGS.ERROR_LOAD'));
        console.error('Load goods receipt error:', err);
        this.dialogRef.close(false);
      }
    });
  }

  get total(): number {
    if (!this.form) {
      return 0;
    }

    return this.form.controls.items.controls.reduce((sum, _, index) => sum + this.lineTotal(index), 0);
  }

  lineTotal(index: number): number {
    const item = this.form?.controls.items.at(index);

    if (!item) {
      return 0;
    }

    return Math.round((item.controls.quantity.value || 0) * (item.controls.unitPrice.value || 0) * 100) / 100;
  }

  unitKey(index: number): string {
    const stockItemId = this.form?.controls.items.at(index).controls.stockItemId.value;
    const stockItem = this.stockItems.find(x => x.id === stockItemId);
    return stockItem ? this.unitKeys[stockItem.unit] : '';
  }

  onAddItem(): void {
    this.form?.controls.items.push(this.formService.createItemForm());
  }

  onRemoveItem(index: number): void {
    this.form?.controls.items.removeAt(index);
  }

  onSubmit(): void {
    if (!this.form || this.isLoading) {
      return;
    }
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isLoading = true;
    this.errorMessage = null;

    if (this.isEditMode && this.data.goodsReceiptId) {
      this.updateGoodsReceipt(this.form);
    } else {
      this.createGoodsReceipt(this.form);
    }
  }

  private buildItems(form: FormGroup<GoodsReceiptForm>): GoodsReceiptCommandItem[] {
    return form.controls.items.controls.map(item => ({
      stockItemId: item.controls.stockItemId.value!,
      quantity: item.controls.quantity.value,
      unitPrice: item.controls.unitPrice.value
    }));
  }

  private createGoodsReceipt(form: FormGroup<GoodsReceiptForm>): void {
    const command: CreateGoodsReceiptCommand = {
      supplierName: form.controls.supplierName.value.trim(),
      supplierDocumentNumber: form.controls.supplierDocumentNumber.value.trim() || null,
      receivedAtUtc: toUtcDateIso(form.controls.receivedAt.value)!,
      note: form.controls.note.value.trim() || null,
      items: this.buildItems(form)
    };

    this.api.create(command).subscribe({
      next: () => {
        this.dialogRef.close(true);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = applyServerErrors(form, err);
        console.error('Create goods receipt error:', err);
      }
    });
  }

  private updateGoodsReceipt(form: FormGroup<GoodsReceiptForm>): void {
    const command: UpdateGoodsReceiptCommand = {
      supplierName: form.controls.supplierName.value.trim(),
      supplierDocumentNumber: form.controls.supplierDocumentNumber.value.trim() || null,
      receivedAtUtc: toUtcDateIso(form.controls.receivedAt.value)!,
      note: form.controls.note.value.trim() || null,
      items: this.buildItems(form)
    };

    this.api.update(this.data.goodsReceiptId!, command).subscribe({
      next: () => {
        this.dialogRef.close(true);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = applyServerErrors(form, err);
        console.error('Update goods receipt error:', err);
      }
    });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
