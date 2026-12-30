import { NgModule } from '@angular/core';

import { PosRoutingModule } from './pos-routing-module';
import { SharedModule } from '../shared/shared-module';
import { AccountModule } from '../account/account-module';
import { PosLayoutComponent } from './pos-layout/pos-layout.component';
import { FloorPlanComponent } from './floor-plan/floor-plan.component';
import { OpenShiftDialogComponent } from './open-shift-dialog/open-shift-dialog.component';
import { TableOrderComponent } from './table-order/table-order.component';
import { PaymentDialogComponent } from './payment-dialog/payment-dialog.component';
import { VoidItemDialogComponent } from './void-item-dialog/void-item-dialog.component';
import { ReceiptsComponent } from './receipts/receipts.component';
import { RefundDialogComponent } from './refund-dialog/refund-dialog.component';

@NgModule({
  declarations: [
    PosLayoutComponent,
    FloorPlanComponent,
    OpenShiftDialogComponent,
    TableOrderComponent,
    PaymentDialogComponent,
    VoidItemDialogComponent,
    ReceiptsComponent,
    RefundDialogComponent,
  ],
  imports: [
    PosRoutingModule,
    SharedModule,
    AccountModule,
  ]
})
export class PosModule { }
