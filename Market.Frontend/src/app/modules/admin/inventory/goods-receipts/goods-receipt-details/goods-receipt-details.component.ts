import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { GoodsReceiptsApiService } from '../../../../../api-services/goods-receipts/goods-receipts-api.service';
import {
  GetGoodsReceiptByIdQueryDto,
  GoodsReceiptStatus,
  goodsReceiptStatusKeys
} from '../../../../../api-services/goods-receipts/goods-receipts-api.model';
import { stockUnitKeys } from '../../../../../api-services/stock-items/stock-items-api.model';

export interface GoodsReceiptDetailsDialogData {
  goodsReceiptId: number;
}

@Component({
  selector: 'app-goods-receipt-details',
  standalone: false,
  templateUrl: './goods-receipt-details.component.html',
  styleUrl: './goods-receipt-details.component.scss',
})
export class GoodsReceiptDetailsComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<GoodsReceiptDetailsComponent>);
  private data = inject<GoodsReceiptDetailsDialogData>(MAT_DIALOG_DATA);
  private api = inject(GoodsReceiptsApiService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  receipt: GetGoodsReceiptByIdQueryDto | null = null;
  isLoading = false;
  errorMessage: string | null = null;
  displayedColumns: string[] = ['stockItem', 'quantity', 'unitPrice', 'lineTotal'];
  unitKeys = stockUnitKeys;
  statusKeys = goodsReceiptStatusKeys;
  GoodsReceiptStatus = GoodsReceiptStatus;

  ngOnInit(): void {
    this.isLoading = true;

    this.api.getById(this.data.goodsReceiptId).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (receipt) => {
        this.receipt = receipt;
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = this.translate.instant('GOODS_RECEIPTS.DIALOGS.ERROR_LOAD');
        console.error('Load goods receipt error:', err);
      }
    });
  }

  onPost(): void {
    this.dialogRef.close('post');
  }

  onClose(): void {
    this.dialogRef.close();
  }
}
