import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { FormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { StockItemsApiService } from '../../../../../api-services/stock-items/stock-items-api.service';
import { ToasterService } from '../../../../../core/services/toaster.service';
import {
  CreateStockItemCommand,
  StockUnitType,
  stockUnitKeys,
  UpdateStockItemCommand
} from '../../../../../api-services/stock-items/stock-items-api.model';
import { StockItemForm, StockItemFormService } from '../services/stock-item-form.service';
import { applyServerErrors } from '../../../../../core/forms/server-errors';

export interface StockItemDialogData {
  mode: 'create' | 'edit';
  stockItemId?: number;
}

@Component({
  selector: 'app-stock-item-upsert',
  standalone: false,
  templateUrl: './stock-item-upsert.component.html',
  styleUrl: './stock-item-upsert.component.scss',
  providers: [StockItemFormService]
})
export class StockItemUpsertComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<StockItemUpsertComponent>);
  private data = inject<StockItemDialogData>(MAT_DIALOG_DATA);
  private api = inject(StockItemsApiService);
  protected formService = inject(StockItemFormService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  form?: FormGroup<StockItemForm>;
  isLoading = false;
  errorMessage: string | null = null;
  isEditMode = false;
  currentQuantity = 0;
  units = Object.values(StockUnitType).filter((x): x is StockUnitType => typeof x === 'number');
  unitKeys = stockUnitKeys;

  ngOnInit(): void {
    this.isEditMode = this.data.mode === 'edit';

    if (this.isEditMode && this.data.stockItemId) {
      this.loadStockItem(this.data.stockItemId);
    } else {
      this.form = this.formService.createStockItemForm();
    }
  }

  private loadStockItem(id: number): void {
    this.isLoading = true;

    this.api.getById(id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (stockItem) => {
        this.currentQuantity = stockItem.quantity;
        this.form = this.formService.createStockItemForm(stockItem);
        this.isLoading = false;
      },
      error: (err) => {
        this.toaster.error(this.translate.instant('STOCK_ITEMS.DIALOGS.ERROR_LOAD'));
        console.error('Load stock item error:', err);
        this.dialogRef.close(false);
      }
    });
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

    if (this.isEditMode && this.data.stockItemId) {
      this.updateStockItem(this.form);
    } else {
      this.createStockItem(this.form);
    }
  }

  private createStockItem(form: FormGroup<StockItemForm>): void {
    const command: CreateStockItemCommand = {
      name: form.controls.name.value.trim(),
      unit: form.controls.unit.value,
      quantity: form.controls.quantity.value,
      minQuantity: form.controls.minQuantity.value,
      allowNegative: form.controls.allowNegative.value,
      isActive: form.controls.isActive.value
    };

    this.api.create(command).subscribe({
      next: () => {
        this.dialogRef.close(true);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = applyServerErrors(form, err);
        console.error('Create stock item error:', err);
      }
    });
  }

  private updateStockItem(form: FormGroup<StockItemForm>): void {
    const command: UpdateStockItemCommand = {
      name: form.controls.name.value.trim(),
      unit: form.controls.unit.value,
      minQuantity: form.controls.minQuantity.value,
      allowNegative: form.controls.allowNegative.value,
      isActive: form.controls.isActive.value
    };

    this.api.update(this.data.stockItemId!, command).subscribe({
      next: () => {
        this.dialogRef.close(true);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = applyServerErrors(form, err);
        console.error('Update stock item error:', err);
      }
    });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
