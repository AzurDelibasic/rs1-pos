import { Component, inject, OnInit } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseListPagedComponent } from '../../../../../core/components/base-classes/base-list-paged-component';
import { StockItemsApiService } from '../../../../../api-services/stock-items/stock-items-api.service';
import {
  ListStockMovementsQueryDto,
  ListStockMovementsRequest,
  StockMovementType,
  stockMovementTypeKeys,
  StockUnitType,
  stockUnitKeys
} from '../../../../../api-services/stock-items/stock-items-api.model';

export interface StockMovementsDialogData {
  stockItemId: number;
  name: string;
  unit: StockUnitType;
  quantity: number;
}

@Component({
  selector: 'app-stock-movements-dialog',
  standalone: false,
  templateUrl: './stock-movements-dialog.component.html',
  styleUrl: './stock-movements-dialog.component.scss',
})
export class StockMovementsDialogComponent
  extends BaseListPagedComponent<ListStockMovementsQueryDto, ListStockMovementsRequest>
  implements OnInit
{
  private dialogRef = inject(MatDialogRef<StockMovementsDialogComponent>);
  protected data = inject<StockMovementsDialogData>(MAT_DIALOG_DATA);
  private api = inject(StockItemsApiService);
  private translate = inject(TranslateService);

  displayedColumns: string[] = ['occurredAtUtc', 'type', 'quantity', 'quantityAfter', 'document', 'user'];
  types = Object.values(StockMovementType).filter((x): x is StockMovementType => typeof x === 'number');
  typeKeys = stockMovementTypeKeys;
  unitKeys = stockUnitKeys;

  constructor() {
    super();
    this.request = new ListStockMovementsRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.movements(this.data.stockItemId, this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('STOCK_MOVEMENTS.ERROR_LOAD'));
        console.error('Load stock movements error:', err);
      },
    });
  }

  onTypeFilterChange(type: StockMovementType | null): void {
    this.request.type = type;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onClose(): void {
    this.dialogRef.close();
  }
}
