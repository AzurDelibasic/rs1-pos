import { Component, inject, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { StockItemsApiService } from '../../../../api-services/stock-items/stock-items-api.service';
import {
  ListStockItemsQueryDto,
  ListStockItemsRequest,
  StockUnitType,
  stockUnitKeys
} from '../../../../api-services/stock-items/stock-items-api.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { StockItemUpsertComponent } from './stock-item-upsert/stock-item-upsert.component';
import { StockMovementsDialogComponent } from './stock-movements-dialog/stock-movements-dialog.component';

@Component({
  selector: 'app-stock-items',
  standalone: false,
  templateUrl: './stock-items.component.html',
  styleUrl: './stock-items.component.scss',
})
export class StockItemsComponent
  extends BaseListPagedComponent<ListStockItemsQueryDto, ListStockItemsRequest>
  implements OnInit
{
  private api = inject(StockItemsApiService);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);

  displayedColumns: string[] = ['name', 'unit', 'quantity', 'minQuantity', 'recipeCount', 'isActive', 'actions'];
  showOnlyActive = true;
  showOnlyLowStock = false;
  units = Object.values(StockUnitType).filter((x): x is StockUnitType => typeof x === 'number');
  unitKeys = stockUnitKeys;

  constructor() {
    super();
    this.request = new ListStockItemsRequest();
    this.request.onlyActive = true;
  }

  ngOnInit(): void {
    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('STOCK_ITEMS.DIALOGS.ERROR_LOAD_LIST'));
        console.error('Load stock items error:', err);
      },
    });
  }

  onSearchChange(searchTerm: string): void {
    this.request.search = searchTerm;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onUnitFilterChange(unit: StockUnitType | null): void {
    this.request.unit = unit;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onToggleActiveFilter(checked: boolean): void {
    this.showOnlyActive = checked;
    this.request.onlyActive = checked ? true : null;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onToggleLowStockFilter(checked: boolean): void {
    this.showOnlyLowStock = checked;
    this.request.onlyLowStock = checked ? true : null;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onCreate(): void {
    const dialogRef = this.dialog.open(StockItemUpsertComponent, {
      width: '520px',
      maxWidth: '90vw',
      panelClass: 'stock-item-dialog',
      autoFocus: true,
      disableClose: false,
      data: {
        mode: 'create',
      },
    });

    dialogRef.afterClosed().subscribe((success: boolean) => {
      if (success) {
        this.dialogHelper.stockItem.showCreateSuccess().subscribe();
        this.loadPagedData();
      }
    });
  }

  onEdit(stockItem: ListStockItemsQueryDto): void {
    const dialogRef = this.dialog.open(StockItemUpsertComponent, {
      width: '520px',
      maxWidth: '90vw',
      panelClass: 'stock-item-dialog',
      autoFocus: true,
      disableClose: false,
      data: {
        mode: 'edit',
        stockItemId: stockItem.id,
      },
    });

    dialogRef.afterClosed().subscribe((success: boolean) => {
      if (success) {
        this.dialogHelper.stockItem.showUpdateSuccess().subscribe();
        this.loadPagedData();
      }
    });
  }

  onShowMovements(stockItem: ListStockItemsQueryDto): void {
    this.dialog.open(StockMovementsDialogComponent, {
      width: '900px',
      maxWidth: '95vw',
      panelClass: 'stock-movements-dialog',
      autoFocus: false,
      data: {
        stockItemId: stockItem.id,
        name: stockItem.name,
        unit: stockItem.unit,
        quantity: stockItem.quantity,
      },
    });
  }

  onDelete(stockItem: ListStockItemsQueryDto): void {
    this.dialogHelper.stockItem.confirmDelete(stockItem.name).subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(stockItem);
      }
    });
  }

  private performDelete(stockItem: ListStockItemsQueryDto): void {
    this.startLoading();

    this.api.delete(stockItem.id).subscribe({
      next: () => {
        this.dialogHelper.stockItem.showDeleteSuccess().subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();

        this.dialogHelper.showError(
          'DIALOGS.TITLES.ERROR',
          err.status === 409 ? getErrorMessage(err) : 'STOCK_ITEMS.DIALOGS.ERROR_DELETE'
        ).subscribe();

        console.error('Delete stock item error:', err);
      },
    });
  }
}
