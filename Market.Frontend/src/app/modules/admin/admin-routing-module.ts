import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { ProductsComponent } from './catalogs/products/products.component';
import { ProductsAddComponent } from './catalogs/products/products-add/products-add.component';
import { ProductsEditComponent } from './catalogs/products/products-edit/products-edit.component';
import { ProductCategoriesComponent } from './catalogs/product-categories/product-categories.component';
import {MyProfileComponent} from '../account/my-profile/my-profile.component';
import {AdminSettingsComponent} from './admin-settings/admin-settings.component';
import {ExchangeRatesComponent} from './finance/exchange-rates/exchange-rates.component';
import {RegionsComponent} from './venue/regions/regions.component';
import {TablesComponent} from './venue/tables/tables.component';
import {myAuthData, myAuthGuard} from '../../core/guards/my-auth-guard';
import {CashRegistersComponent} from './shifts/cash-registers/cash-registers.component';
import {ShiftsComponent} from './shifts/shifts/shifts.component';
import {CountriesComponent} from './settings/countries/countries.component';
import {StockItemsComponent} from './inventory/stock-items/stock-items.component';
import {RecipeItemsComponent} from './inventory/recipe-items/recipe-items.component';
import {GoodsReceiptsComponent} from './inventory/goods-receipts/goods-receipts.component';

const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      // PRODUCTS
      {
        path: 'products',
        component: ProductsComponent,
      },
      {
        path: 'products/add',
        component: ProductsAddComponent,
      },
      {
        path: 'products/:id/edit',
        component: ProductsEditComponent,
      },

      // PRODUCT CATEGORIES
      {
        path: 'product-categories',
        component: ProductCategoriesComponent,
      },

      {
        path: 'regions',
        component: RegionsComponent,
      },
      {
        path: 'tables',
        component: TablesComponent,
      },
      {
        path: 'cash-registers',
        component: CashRegistersComponent,
      },
      {
        path: 'shifts',
        component: ShiftsComponent,
      },

      // INVENTORY
      {
        path: 'stock-items',
        component: StockItemsComponent,
      },
      {
        path: 'recipe-items',
        component: RecipeItemsComponent,
      },
      {
        path: 'goods-receipts',
        component: GoodsReceiptsComponent,
      },

      // FINANCE
      {
        path: 'exchange-rates',
        canActivate: [myAuthGuard],
        data: myAuthData({ requireAdmin: true }),
        component: ExchangeRatesComponent,
      },
      {
        path: 'countries',
        canActivate: [myAuthGuard],
        data: myAuthData({ requireAdmin: true }),
        component: CountriesComponent,
      },

      // POSTAVKE APLIKACIJE (prazna stranica – ovdje idu postavke vaše aplikacije)
      {
        path: 'settings',
        canActivate: [myAuthGuard],
        data: myAuthData({ requireAdmin: true }),
        component: AdminSettingsComponent,
      },

      // MOJ PROFIL (ista stranica kao /pos/profile, deklarisana u AccountModule)
      {
        path: 'profile',
        component: MyProfileComponent,
      },

      // default admin route → /admin/products
      {
        path: '',
        redirectTo: 'products',
        pathMatch: 'full',
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class AdminRoutingModule {}
