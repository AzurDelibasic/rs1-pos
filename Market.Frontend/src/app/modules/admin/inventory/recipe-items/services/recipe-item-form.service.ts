import { Injectable } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { GetRecipeItemByIdQueryDto } from '../../../../../api-services/recipe-items/recipe-items-api.model';

export interface RecipeItemForm {
  productId: FormControl<number | null>;
  stockItemId: FormControl<number | null>;
  quantity: FormControl<number>;
}

@Injectable()
export class RecipeItemFormService {
  readonly quantityMin = 0.001;
  readonly quantityMax = 1000;

  createRecipeItemForm(recipeItem?: GetRecipeItemByIdQueryDto, productId?: number | null): FormGroup<RecipeItemForm> {
    return new FormGroup<RecipeItemForm>({
      productId: new FormControl<number | null>(recipeItem?.productId ?? productId ?? null, [
        Validators.required
      ]),
      stockItemId: new FormControl<number | null>(recipeItem?.stockItemId ?? null, [
        Validators.required
      ]),
      quantity: new FormControl(recipeItem?.quantity ?? 1, {
        nonNullable: true,
        validators: [Validators.required, Validators.min(this.quantityMin), Validators.max(this.quantityMax)]
      })
    });
  }
}
