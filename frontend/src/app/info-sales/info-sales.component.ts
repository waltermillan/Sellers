import { Component, OnInit } from '@angular/core';
import { SaleDTO } from '../models/saleDTO.model';
import { SaleDTOService } from '../services/sale-dto.service';
import { MessageService } from '../services/message.service';
import { ExportService } from '../services/export.service';
import { CommonService } from '../services/common.service';
import { GLOBAL_CONFIG } from '../config/config.global';
import { SaleProcessedService } from '../services/saleProcessed.service';

@Component({
  selector: 'app-info-sales',
  templateUrl: './info-sales.component.html',
  styleUrl: './info-sales.component.css'
})
export class InfoSalesComponent implements OnInit {

  salesDTO: SaleDTO[] = [];
  allSales: SaleDTO[] = [];
  page = 1;
  readonly pageSize = 10;
  totalCount = 0;

  constructor(private saleDTOService: SaleDTOService,
              public messageService: MessageService,
              private exportService: ExportService,
              private commonService: CommonService,
              private saleProcessedService: SaleProcessedService) {}

  ngOnInit(): void {
    this.loadPage();
  }

  loadPage(): void {
    this.saleDTOService.getPage(this.page, this.pageSize).subscribe({
      next: (result) => {
        this.salesDTO = result.items;
        this.totalCount = result.totalCount;
      },
      error: () => this.showMessage('There was an error listing sales. Please try again.')
    });
  }

  goToPage(page: number): void {
    this.page = page;
    this.loadPage();
  }

  // Loads the whole list into the off-screen export table, then runs the export
  private exportAll(exportFn: () => void): void {
    this.saleDTOService.getAll().subscribe({
      next: (data: SaleDTO[]) => {
        this.allSales = data;
        setTimeout(exportFn); // wait until Angular renders the export table
      },
      error: () => this.showMessage('There was an error exporting the sales. Please try again.')
    });
  }

  exportToExcel(): void {
    const fileName = GLOBAL_CONFIG.infoFileName + this.commonService.getCompleteFormattedDate() + '.xls';
    this.exportAll(() => this.exportService.exportTableToExcel('tblSalesExport', fileName));
  }

  exportToPDF(): void {
    const fileName = GLOBAL_CONFIG.infoFileName + this.commonService.getCompleteFormattedDate() + '.pdf';
    this.exportAll(() => this.exportService.exportTableToPDF('tblSalesExport', fileName));
  }

  processSales(): void {
    this.saleProcessedService.addBulk().subscribe({
      next: () => {
        this.showMessage('Sales processed, historic registered and original records deleted successfully.');
        this.page = 1;
        this.loadPage();
      },
      error: (error) => {
        console.error('Error processing sales.', error);
        this.showMessage(error.error?.message ??
          'There was an error processing sales. Please check the data and try again.');
      }
    });
  }

  private showMessage(message: string): void {
    this.messageService.showMessage = true;
    this.messageService.message = message;
  }

  closeMessage(): void {
    this.messageService.showMessage = false;
  }
}
