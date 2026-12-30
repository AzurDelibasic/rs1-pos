import { Component, inject, LOCALE_ID, OnInit } from '@angular/core';
import { formatNumber } from '@angular/common';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { OrdersApiService } from '../../../api-services/orders/orders-api.service';
import { ToasterService } from '../../../core/services/toaster.service';
import {
  AddOrderRefundCommandDto,
  ListReceiptsQueryDto,
  ListReceiptsRequest,
} from '../../../api-services/orders/orders-api.model';
import { toUtcDateIso } from '../../../core/forms/utc-date';
import { RefundDialogComponent, RefundDialogData } from '../refund-dialog/refund-dialog.component';

@Component({
  selector: 'app-receipts',
  standalone: false,
  templateUrl: './receipts.component.html',
  styleUrl: './receipts.component.scss',
})
export class ReceiptsComponent
  extends BaseListPagedComponent<ListReceiptsQueryDto, ListReceiptsRequest>
  implements OnInit
{
  private api = inject(OrdersApiService);
  private dialog = inject(MatDialog);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private locale = inject(LOCALE_ID);

  displayedColumns: string[] = [
    'closedAtUtc',
    'referenceNumber',
    'tableLabel',
    'waiterFullName',
    'totalAmount',
    'refundedAmount',
    'actions',
  ];
  dateFrom: Date | null = null;
  dateTo: Date | null = null;

  constructor() {
    super();
    this.request = new ListReceiptsRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.listReceipts(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('POS.RECEIPTS.ERROR_LOAD_LIST'));
        console.error('Load receipts error:', err);
      },
    });
  }

  onSearchChange(searchTerm: string): void {
    this.request.search = searchTerm;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onDateFilterChange(): void {
    this.request.dateFromUtc = toUtcDateIso(this.dateFrom);
    this.request.dateToUtc = toUtcDateIso(this.dateTo);
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onOnlyWithRefundsChange(value: boolean): void {
    this.request.onlyWithRefunds = value || null;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  hasFilters(): boolean {
    return !!(
      this.request.search ||
      this.request.dateFromUtc ||
      this.request.dateToUtc ||
      this.request.onlyWithRefunds
    );
  }

  onRefund(receipt: ListReceiptsQueryDto): void {
    const data: RefundDialogData = {
      orderId: receipt.id,
      referenceNumber: receipt.referenceNumber,
    };

    const dialogRef = this.dialog.open(RefundDialogComponent, {
      width: '680px',
      maxWidth: '95vw',
      panelClass: 'refund-dialog',
      autoFocus: false,
      disableClose: false,
      data,
    });

    dialogRef.afterClosed().subscribe((result: AddOrderRefundCommandDto | null) => {
      if (!result) {
        return;
      }
      this.toaster.success(this.translate.instant('POS.RECEIPTS.REFUND_SUCCESS', {
        amount: formatNumber(result.amount, this.locale, '1.2-2'),
        symbol: result.currencySymbol,
        base: formatNumber(result.amountInBase, this.locale, '1.2-2'),
      }));
      this.loadPagedData();
    });
  }
}
