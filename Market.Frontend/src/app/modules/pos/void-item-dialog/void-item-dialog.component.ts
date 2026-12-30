import { Component, inject, OnInit } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { FormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { OrdersApiService } from '../../../api-services/orders/orders-api.service';
import {
  GetTableOrderQueryDtoItem,
  VoidOrderItemCommand,
  VoidOrderItemCommandDto
} from '../../../api-services/orders/orders-api.model';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { VoidItemForm, VoidItemFormService } from '../services/void-item-form.service';

export interface VoidItemDialogData {
  orderId: number;
  referenceNumber: string;
  item: GetTableOrderQueryDtoItem;
}

@Component({
  selector: 'app-void-item-dialog',
  standalone: false,
  templateUrl: './void-item-dialog.component.html',
  styleUrl: './void-item-dialog.component.scss',
  providers: [VoidItemFormService]
})
export class VoidItemDialogComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<VoidItemDialogComponent>);
  protected data = inject<VoidItemDialogData>(MAT_DIALOG_DATA);
  private api = inject(OrdersApiService);
  protected formService = inject(VoidItemFormService);
  private translate = inject(TranslateService);

  readonly quickReasons = [
    'POS.VOID.QUICK_REASONS.CHANGED_MIND',
    'POS.VOID.QUICK_REASONS.WRONG_ENTRY',
    'POS.VOID.QUICK_REASONS.COMPLAINT',
  ];

  form!: FormGroup<VoidItemForm>;
  isLoading = false;
  errorMessage: string | null = null;

  ngOnInit(): void {
    this.form = this.formService.createVoidItemForm(this.data.item.quantity);
  }

  get voidAmount(): number {
    const quantity = this.form.controls.quantity.value ?? 0;
    return Math.round((quantity * this.data.item.unitPrice + Number.EPSILON) * 100) / 100;
  }

  onQuickReason(reasonKey: string): void {
    this.form.controls.reason.setValue(this.translate.instant(reasonKey));
    this.form.controls.reason.markAsTouched();
  }

  onSubmit(): void {
    if (this.isLoading) {
      return;
    }
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const command: VoidOrderItemCommand = {
      quantity: value.quantity!,
      reason: value.reason.trim(),
      returnToStock: value.returnToStock,
    };

    this.isLoading = true;
    this.errorMessage = null;

    this.api.voidItem(this.data.orderId, this.data.item.id, command).subscribe({
      next: (result: VoidOrderItemCommandDto) => {
        this.dialogRef.close(result);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = applyServerErrors(this.form, err);
        console.error('Void item error:', err);
      }
    });
  }

  onCancel(): void {
    this.dialogRef.close(null);
  }
}
