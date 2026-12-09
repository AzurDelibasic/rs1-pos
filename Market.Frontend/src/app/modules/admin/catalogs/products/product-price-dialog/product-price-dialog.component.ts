import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { FormGroup } from '@angular/forms';
import { DecimalPipe } from '@angular/common';
import { TranslateService } from '@ngx-translate/core';
import { ProductsApiService } from '../../../../../api-services/products/products-api.service';
import {
  ChangeProductPriceCommand,
  ListProductPricesQueryDto
} from '../../../../../api-services/products/products-api.models';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { allItemsPaging } from '../../../../../core/models/paging/paging-utils';
import { applyServerErrors } from '../../../../../core/forms/server-errors';
import { DialogHelperService } from '../../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../../shared/models/dialog-config.model';
import { ProductFormService, ProductPriceForm } from '../services/product-form.service';

export interface ProductPriceDialogData {
  productId: number;
  productName: string;
}

@Component({
  selector: 'app-product-price-dialog',
  standalone: false,
  templateUrl: './product-price-dialog.component.html',
  styleUrl: './product-price-dialog.component.scss',
  providers: [ProductFormService, DecimalPipe]
})
export class ProductPriceDialogComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<ProductPriceDialogComponent>);
  protected data = inject<ProductPriceDialogData>(MAT_DIALOG_DATA);
  private api = inject(ProductsApiService);
  protected formService = inject(ProductFormService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private dialogHelper = inject(DialogHelperService);
  private decimalPipe = inject(DecimalPipe);
  private destroyRef = inject(DestroyRef);

  form!: FormGroup<ProductPriceForm>;
  prices: ListProductPricesQueryDto[] = [];
  isLoading = false;
  isSaving = false;
  errorMessage: string | null = null;
  changed = false;
  readonly today = new Date(new Date().getFullYear(), new Date().getMonth(), new Date().getDate());

  ngOnInit(): void {
    this.form = this.formService.createPriceForm();
    this.loadPrices();
  }

  private loadPrices(): void {
    this.isLoading = true;

    this.api
      .listPrices(this.data.productId, { paging: allItemsPaging })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.prices = response.items;
          this.isLoading = false;
        },
        error: (err) => {
          this.isLoading = false;
          this.toaster.error(this.translate.instant('PRODUCTS.PRICES.ERROR_LOAD'));
          console.error('Load product prices error:', err);
        }
      });
  }

  private selectedValidFrom(): Date | null {
    const value = this.form.getRawValue();
    if (!value.validFromDate || !value.validFromTime) {
      return null;
    }
    const [hours, minutes] = value.validFromTime.split(':').map(Number);
    const date = value.validFromDate;
    return new Date(date.getFullYear(), date.getMonth(), date.getDate(), hours, minutes);
  }

  private sameMinute(iso: string, date: Date): boolean {
    const minute = 60 * 1000;
    return Math.floor(new Date(iso).getTime() / minute) === Math.floor(date.getTime() / minute);
  }

  private formatPrice(price: ListProductPricesQueryDto): string {
    return `${this.decimalPipe.transform(price.price, '1.2-2')} KM`;
  }

  onSubmit(): void {
    if (this.isSaving) {
      return;
    }
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const validFrom = this.selectedValidFrom();
    if (!validFrom) {
      return;
    }

    const existing = this.prices.find(p => this.sameMinute(p.validFromUtc, validFrom));

    if (existing) {
      this.dialogHelper.productPrice.confirmReplace(this.formatPrice(existing)).subscribe(result => {
        if (result && result.button === DialogButton.DELETE) {
          this.replacePrice(existing, validFrom);
        }
      });
      return;
    }

    this.savePrice(validFrom);
  }

  private replacePrice(existing: ListProductPricesQueryDto, validFrom: Date): void {
    this.isSaving = true;
    this.errorMessage = null;

    this.api.deletePrice(this.data.productId, existing.id).subscribe({
      next: () => {
        this.changed = true;
        this.savePrice(validFrom);
      },
      error: (err) => {
        this.isSaving = false;
        this.errorMessage = applyServerErrors(this.form, err);
        console.error('Delete product price error:', err);
      }
    });
  }

  private savePrice(validFrom: Date): void {
    const command: ChangeProductPriceCommand = {
      price: this.form.controls.price.value!,
      validFromUtc: validFrom.toISOString(),
    };

    this.isSaving = true;
    this.errorMessage = null;

    this.api.changePrice(this.data.productId, command).subscribe({
      next: () => {
        this.isSaving = false;
        this.changed = true;
        this.toaster.success(this.translate.instant('PRODUCTS.PRICES.SUCCESS'));
        this.form = this.formService.createPriceForm();
        this.loadPrices();
      },
      error: (err) => {
        this.isSaving = false;
        this.errorMessage = applyServerErrors(this.form, err);
        this.loadPrices();
        console.error('Change product price error:', err);
      }
    });
  }

  onDeletePrice(price: ListProductPricesQueryDto): void {
    this.dialogHelper.productPrice.confirmDelete(this.formatPrice(price)).subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.api.deletePrice(this.data.productId, price.id).subscribe({
          next: () => {
            this.changed = true;
            this.toaster.success(this.translate.instant('PRODUCTS.PRICES.DELETED'));
            this.loadPrices();
          },
          error: (err) => {
            this.errorMessage = applyServerErrors(this.form, err);
            console.error('Delete product price error:', err);
          }
        });
      }
    });
  }

  onClose(): void {
    this.dialogRef.close(this.changed);
  }
}
