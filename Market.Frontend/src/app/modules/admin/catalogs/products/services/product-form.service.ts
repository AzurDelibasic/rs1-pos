import { Injectable, inject } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import {GetProductByIdQueryDto, ProductStationType} from '../../../../../api-services/products/products-api.models';
import {ProductsApiService} from '../../../../../api-services/products/products-api.service';
import {uniqueProductNameValidator} from '../validators/unique-product-name.validator';

/** Tipizirana forma proizvoda (isti oblik za dodavanje i izmjenu). */
export interface ProductPriceForm {
  price: FormControl<number | null>;
  validFromDate: FormControl<Date | null>;
  validFromTime: FormControl<string>;
}

export interface ProductForm {
  name: FormControl<string>;
  description: FormControl<string>;
  price: FormControl<number | null>;
  station: FormControl<ProductStationType>;
  categoryId: FormControl<number | null>;
  isEnabled: FormControl<boolean>;
}

/**
 * Service for creating and managing product forms.
 * Provides reusable form creation with validation for Add and Edit components.
 * Poruke grešaka prikazuje <app-fit-field-error> (core/forms/validation-messages.ts).
 */
@Injectable()
export class ProductFormService {
  private api = inject(ProductsApiService);

  /** isto kao ProductEntity.Constraints na backendu */
  readonly nameMaxLength = 150;
  readonly descriptionMaxLength = 1000;
  readonly priceMax = 1000000;

  readonly stations = [
    { value: ProductStationType.Bar, key: 'PRODUCTS.STATION.BAR' },
    { value: ProductStationType.Kitchen, key: 'PRODUCTS.STATION.KITCHEN' },
  ];

  /**
   * Create a product form with validation.
   * If product data is provided, form is pre-filled (edit mode).
   */
  createProductForm(product?: GetProductByIdQueryDto): FormGroup<ProductForm> {
    return new FormGroup<ProductForm>({
      name: new FormControl(product?.name ?? '', {
        nonNullable: true,
        validators: [
          Validators.required,
          Validators.minLength(3),
          Validators.maxLength(this.nameMaxLength)
        ],
        // naziv mora biti jedinstven – provjera na serveru dok korisnik kuca (vidi validator)
        asyncValidators: [uniqueProductNameValidator(this.api, product?.id)]
      }),
      description: new FormControl(product?.description ?? '', {
        nonNullable: true,
        validators: [Validators.maxLength(this.descriptionMaxLength)]
      }),
      price: new FormControl<number | null>(
        product ? product.currentPrice : null,
        product ? [] : [Validators.required, Validators.min(0.01), Validators.max(this.priceMax)]
      ),
      station: new FormControl(product?.station ?? ProductStationType.Bar, {
        nonNullable: true,
        validators: [Validators.required]
      }),
      categoryId: new FormControl<number | null>(product?.categoryId ?? null, [
        Validators.required
      ]),
      isEnabled: new FormControl(product?.isEnabled ?? true, { nonNullable: true })
    });
  }

  createPriceForm(): FormGroup<ProductPriceForm> {
    return new FormGroup<ProductPriceForm>({
      price: new FormControl<number | null>(null, [
        Validators.required,
        Validators.min(0.01),
        Validators.max(this.priceMax)
      ]),
      validFromDate: new FormControl<Date | null>(new Date(), [Validators.required]),
      validFromTime: new FormControl(this.currentTime(), {
        nonNullable: true,
        validators: [Validators.required, Validators.pattern('^([01]\\d|2[0-3]):[0-5]\\d$')]
      })
    });
  }

  private currentTime(): string {
    const now = new Date();
    return `${String(now.getHours()).padStart(2, '0')}:${String(now.getMinutes()).padStart(2, '0')}`;
  }
}
