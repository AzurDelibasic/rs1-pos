import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { FormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { RecipeItemsApiService } from '../../../../../api-services/recipe-items/recipe-items-api.service';
import { ProductsApiService } from '../../../../../api-services/products/products-api.service';
import { ListProductsQueryDto } from '../../../../../api-services/products/products-api.models';
import { StockItemsApiService } from '../../../../../api-services/stock-items/stock-items-api.service';
import { ListStockItemsQueryDto, stockUnitKeys } from '../../../../../api-services/stock-items/stock-items-api.model';
import { ToasterService } from '../../../../../core/services/toaster.service';
import {
  CreateRecipeItemCommand,
  UpdateRecipeItemCommand
} from '../../../../../api-services/recipe-items/recipe-items-api.model';
import { RecipeItemForm, RecipeItemFormService } from '../services/recipe-item-form.service';
import { applyServerErrors } from '../../../../../core/forms/server-errors';
import { allItemsPaging } from '../../../../../core/models/paging/paging-utils';

export interface RecipeItemDialogData {
  mode: 'create' | 'edit';
  recipeItemId?: number;
  productId?: number | null;
}

@Component({
  selector: 'app-recipe-item-upsert',
  standalone: false,
  templateUrl: './recipe-item-upsert.component.html',
  styleUrl: './recipe-item-upsert.component.scss',
  providers: [RecipeItemFormService]
})
export class RecipeItemUpsertComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<RecipeItemUpsertComponent>);
  private data = inject<RecipeItemDialogData>(MAT_DIALOG_DATA);
  private api = inject(RecipeItemsApiService);
  private productsApi = inject(ProductsApiService);
  private stockItemsApi = inject(StockItemsApiService);
  protected formService = inject(RecipeItemFormService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  form?: FormGroup<RecipeItemForm>;
  products: ListProductsQueryDto[] = [];
  stockItems: ListStockItemsQueryDto[] = [];
  unitKeys = stockUnitKeys;
  isLoading = false;
  errorMessage: string | null = null;
  isEditMode = false;

  ngOnInit(): void {
    this.isEditMode = this.data.mode === 'edit';
    this.loadLookups();

    if (this.isEditMode && this.data.recipeItemId) {
      this.loadRecipeItem(this.data.recipeItemId);
    } else {
      this.form = this.formService.createRecipeItemForm(undefined, this.data.productId);
    }
  }

  get selectedUnitKey(): string | null {
    const stockItem = this.stockItems.find(x => x.id === this.form?.controls.stockItemId.value);
    return stockItem ? this.unitKeys[stockItem.unit] : null;
  }

  private loadLookups(): void {
    this.productsApi
      .list({ paging: allItemsPaging })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => this.products = response.items,
        error: (err) => {
          this.toaster.error(this.translate.instant('RECIPE_ITEMS.DIALOGS.ERROR_LOAD_PRODUCTS'));
          console.error('Load products error:', err);
        }
      });

    this.stockItemsApi
      .list({ onlyActive: true, paging: allItemsPaging })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => this.stockItems = response.items,
        error: (err) => {
          this.toaster.error(this.translate.instant('RECIPE_ITEMS.DIALOGS.ERROR_LOAD_STOCK_ITEMS'));
          console.error('Load stock items error:', err);
        }
      });
  }

  private loadRecipeItem(id: number): void {
    this.isLoading = true;

    this.api.getById(id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (recipeItem) => {
        this.form = this.formService.createRecipeItemForm(recipeItem);
        this.isLoading = false;
      },
      error: (err) => {
        this.toaster.error(this.translate.instant('RECIPE_ITEMS.DIALOGS.ERROR_LOAD'));
        console.error('Load recipe item error:', err);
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

    if (this.isEditMode && this.data.recipeItemId) {
      this.updateRecipeItem(this.form);
    } else {
      this.createRecipeItem(this.form);
    }
  }

  private createRecipeItem(form: FormGroup<RecipeItemForm>): void {
    const command: CreateRecipeItemCommand = {
      productId: form.controls.productId.value ?? 0,
      stockItemId: form.controls.stockItemId.value ?? 0,
      quantity: form.controls.quantity.value
    };

    this.api.create(command).subscribe({
      next: () => {
        this.dialogRef.close(true);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = applyServerErrors(form, err);
        console.error('Create recipe item error:', err);
      }
    });
  }

  private updateRecipeItem(form: FormGroup<RecipeItemForm>): void {
    const command: UpdateRecipeItemCommand = {
      productId: form.controls.productId.value ?? 0,
      stockItemId: form.controls.stockItemId.value ?? 0,
      quantity: form.controls.quantity.value
    };

    this.api.update(this.data.recipeItemId!, command).subscribe({
      next: () => {
        this.dialogRef.close(true);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = applyServerErrors(form, err);
        console.error('Update recipe item error:', err);
      }
    });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
