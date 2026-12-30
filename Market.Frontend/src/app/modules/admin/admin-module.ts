import {NgModule} from '@angular/core';

import {AdminRoutingModule} from './admin-routing-module';
import {ProductsComponent} from './catalogs/products/products.component';
import {ProductsAddComponent} from './catalogs/products/products-add/products-add.component';
import {ProductsEditComponent} from './catalogs/products/products-edit/products-edit.component';
import {AdminLayoutComponent} from './admin-layout/admin-layout.component';
import {ProductCategoriesComponent} from './catalogs/product-categories/product-categories.component';
import {
  ProductCategoryUpsertComponent
} from './catalogs/product-categories/product-category-upsert/product-category-upsert.component';
import {SharedModule} from '../shared/shared-module';
import {AccountModule} from '../account/account-module';
import { ProductImageComponent } from './catalogs/products/product-image/product-image.component';
import { ProductPriceDialogComponent } from './catalogs/products/product-price-dialog/product-price-dialog.component';
import { ExchangeRatesComponent } from './finance/exchange-rates/exchange-rates.component';
import { AdminSettingsComponent } from './admin-settings/admin-settings.component';
import { RegionUpsertComponent } from './venue/regions/region-upsert/region-upsert.component';
import { RegionsComponent } from './venue/regions/regions.component';
import { TableUpsertComponent } from './venue/tables/table-upsert/table-upsert.component';
import { TablesComponent } from './venue/tables/tables.component';
import { CashRegisterUpsertComponent } from './shifts/cash-registers/cash-register-upsert/cash-register-upsert.component';
import { CashRegistersComponent } from './shifts/cash-registers/cash-registers.component';
import { ShiftsComponent } from './shifts/shifts/shifts.component';
import { CountryUpsertComponent } from './settings/countries/country-upsert/country-upsert.component';
import { CountriesComponent } from './settings/countries/countries.component';
import { StockItemsComponent } from './inventory/stock-items/stock-items.component';
import { StockItemUpsertComponent } from './inventory/stock-items/stock-item-upsert/stock-item-upsert.component';
import { StockMovementsDialogComponent } from './inventory/stock-items/stock-movements-dialog/stock-movements-dialog.component';
import { RecipeItemsComponent } from './inventory/recipe-items/recipe-items.component';
import { RecipeItemUpsertComponent } from './inventory/recipe-items/recipe-item-upsert/recipe-item-upsert.component';
import { GoodsReceiptsComponent } from './inventory/goods-receipts/goods-receipts.component';
import { GoodsReceiptUpsertComponent } from './inventory/goods-receipts/goods-receipt-upsert/goods-receipt-upsert.component';
import { GoodsReceiptDetailsComponent } from './inventory/goods-receipts/goods-receipt-details/goods-receipt-details.component';


@NgModule({
  declarations: [
    ProductsComponent,
    ProductsAddComponent,
    ProductsEditComponent,
    AdminLayoutComponent,
    ProductCategoriesComponent,
    ProductCategoryUpsertComponent,
    ProductImageComponent,
    ProductPriceDialogComponent,
    ExchangeRatesComponent,
    AdminSettingsComponent,
    RegionUpsertComponent,
    RegionsComponent,
    TableUpsertComponent,
    TablesComponent,
    CashRegisterUpsertComponent,
    CashRegistersComponent,
    ShiftsComponent,
    CountryUpsertComponent,
    CountriesComponent,
    StockItemsComponent,
    StockItemUpsertComponent,
    StockMovementsDialogComponent,
    RecipeItemsComponent,
    RecipeItemUpsertComponent,
    GoodsReceiptsComponent,
    GoodsReceiptUpsertComponent,
    GoodsReceiptDetailsComponent,
  ],
  imports: [
    AdminRoutingModule,
    SharedModule,
    // "Moj profil" (/admin/profile) – ista stranica kao /pos/profile
    AccountModule,
  ]
})
export class AdminModule { }
