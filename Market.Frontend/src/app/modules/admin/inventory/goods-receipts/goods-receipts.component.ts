import { Component, inject, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { GoodsReceiptsApiService } from '../../../../api-services/goods-receipts/goods-receipts-api.service';
import {
  GoodsReceiptStatus,
  goodsReceiptStatusKeys,
  ListGoodsReceiptsQueryDto,
  ListGoodsReceiptsRequest
} from '../../../../api-services/goods-receipts/goods-receipts-api.model';
import { StockItemsApiService } from '../../../../api-services/stock-items/stock-items-api.service';
import { ListStockItemsQueryDto } from '../../../../api-services/stock-items/stock-items-api.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { allItemsPaging } from '../../../../core/models/paging/paging-utils';
import { toUtcDateIso } from '../../../../core/forms/utc-date';
import { GoodsReceiptUpsertComponent } from './goods-receipt-upsert/goods-receipt-upsert.component';
import { GoodsReceiptDetailsComponent } from './goods-receipt-details/goods-receipt-details.component';

@Component({
  selector: 'app-goods-receipts',
  standalone: false,
  templateUrl: './goods-receipts.component.html',
  styleUrl: './goods-receipts.component.scss',
})
export class GoodsReceiptsComponent
  extends BaseListPagedComponent<ListGoodsReceiptsQueryDto, ListGoodsReceiptsRequest>
  implements OnInit
{
  private api = inject(GoodsReceiptsApiService);
  private stockItemsApi = inject(StockItemsApiService);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);

  displayedColumns: string[] = ['number', 'receivedAt', 'supplier', 'itemCount', 'totalAmount', 'status', 'actions'];
  statuses = Object.values(GoodsReceiptStatus).filter((x): x is GoodsReceiptStatus => typeof x === 'number');
  statusKeys = goodsReceiptStatusKeys;
  GoodsReceiptStatus = GoodsReceiptStatus;
  stockItems: ListStockItemsQueryDto[] = [];
  dateFrom: Date | null = null;
  dateTo: Date | null = null;

  constructor() {
    super();
    this.request = new ListGoodsReceiptsRequest();
  }

  ngOnInit(): void {
    this.loadStockItems();
    this.initList();
  }

  private loadStockItems(): void {
    this.stockItemsApi.list({ paging: allItemsPaging }).subscribe({
      next: (response) => this.stockItems = response.items,
      error: (err) => console.error('Load stock items error:', err)
    });
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('GOODS_RECEIPTS.DIALOGS.ERROR_LOAD_LIST'));
        console.error('Load goods receipts error:', err);
      },
    });
  }

  get hasFilters(): boolean {
    return !!(
      this.request.search ||
      this.request.status ||
      this.request.stockItemId ||
      this.request.dateFromUtc ||
      this.request.dateToUtc
    );
  }

  onSearchChange(searchTerm: string): void {
    this.request.search = searchTerm;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onStatusFilterChange(status: GoodsReceiptStatus | null): void {
    this.request.status = status;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onStockItemFilterChange(stockItemId: number | null): void {
    this.request.stockItemId = stockItemId;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onDateFilterChange(): void {
    this.request.dateFromUtc = toUtcDateIso(this.dateFrom);
    this.request.dateToUtc = toUtcDateIso(this.dateTo);
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onCreate(): void {
    const dialogRef = this.dialog.open(GoodsReceiptUpsertComponent, {
      width: '900px',
      maxWidth: '95vw',
      panelClass: 'goods-receipt-dialog',
      autoFocus: true,
      disableClose: false,
      data: {
        mode: 'create',
      },
    });

    dialogRef.afterClosed().subscribe((success: boolean) => {
      if (success) {
        this.dialogHelper.goodsReceipt.showCreateSuccess().subscribe();
        this.loadPagedData();
      }
    });
  }

  onEdit(receipt: ListGoodsReceiptsQueryDto): void {
    const dialogRef = this.dialog.open(GoodsReceiptUpsertComponent, {
      width: '900px',
      maxWidth: '95vw',
      panelClass: 'goods-receipt-dialog',
      autoFocus: true,
      disableClose: false,
      data: {
        mode: 'edit',
        goodsReceiptId: receipt.id,
      },
    });

    dialogRef.afterClosed().subscribe((success: boolean) => {
      if (success) {
        this.dialogHelper.goodsReceipt.showUpdateSuccess().subscribe();
        this.loadPagedData();
      }
    });
  }

  onDetails(receipt: ListGoodsReceiptsQueryDto): void {
    const dialogRef = this.dialog.open(GoodsReceiptDetailsComponent, {
      width: '820px',
      maxWidth: '95vw',
      panelClass: 'goods-receipt-details-dialog',
      autoFocus: false,
      data: {
        goodsReceiptId: receipt.id,
      },
    });

    dialogRef.afterClosed().subscribe((result: string | undefined) => {
      if (result === 'post') {
        this.onPost(receipt);
      }
    });
  }

  onPost(receipt: ListGoodsReceiptsQueryDto): void {
    this.dialogHelper.goodsReceipt.confirmPost(receipt.number).subscribe(result => {
      if (result && result.button === DialogButton.YES) {
        this.performPost(receipt);
      }
    });
  }

  private performPost(receipt: ListGoodsReceiptsQueryDto): void {
    this.startLoading();

    this.api.post(receipt.id).subscribe({
      next: () => {
        this.dialogHelper.goodsReceipt.showPostSuccess().subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();

        this.dialogHelper.showError(
          'DIALOGS.TITLES.ERROR',
          err.status === 409 ? getErrorMessage(err) : 'GOODS_RECEIPTS.DIALOGS.ERROR_POST'
        ).subscribe();

        console.error('Post goods receipt error:', err);
      },
    });
  }

  onDelete(receipt: ListGoodsReceiptsQueryDto): void {
    this.dialogHelper.goodsReceipt.confirmDelete(receipt.number).subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(receipt);
      }
    });
  }

  private performDelete(receipt: ListGoodsReceiptsQueryDto): void {
    this.startLoading();

    this.api.delete(receipt.id).subscribe({
      next: () => {
        this.dialogHelper.goodsReceipt.showDeleteSuccess().subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();

        this.dialogHelper.showError(
          'DIALOGS.TITLES.ERROR',
          err.status === 409 ? getErrorMessage(err) : 'GOODS_RECEIPTS.DIALOGS.ERROR_DELETE'
        ).subscribe();

        console.error('Delete goods receipt error:', err);
      },
    });
  }
}
