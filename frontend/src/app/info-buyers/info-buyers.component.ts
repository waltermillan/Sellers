import { Component, OnInit } from '@angular/core';
import { Buyer } from '../models/buyer.model';
import { BuyerService } from '../services/buyer.service';
import { MessageService } from '../services/message.service';
import { ExportService } from '../services/export.service';
import { CommonService } from '../services/common.service';
import { GLOBAL_CONFIG } from '../config/config.global';

@Component({
  selector: 'app-info-buyers',
  templateUrl: './info-buyers.component.html',
  styleUrl: './info-buyers.component.css'
})
export class InfoBuyersComponent implements OnInit {

  buyers: Buyer[] = [];
  allBuyers: Buyer[] = [];
  page = 1;
  readonly pageSize = 10;
  totalCount = 0;

  constructor(private buyerService: BuyerService,
              public messageService: MessageService,
              private exportService: ExportService,
              private commonService: CommonService) {}

  ngOnInit(): void {
    this.loadPage();
  }

  loadPage(): void {
    this.buyerService.getPage(this.page, this.pageSize).subscribe({
      next: (result) => {
        this.buyers = result.items;
        this.totalCount = result.totalCount;
      },
      error: () => this.showMessage('There was an error listing buyers. Please try again.')
    });
  }

  goToPage(page: number): void {
    this.page = page;
    this.loadPage();
  }

  // Loads the whole list into the off-screen export table, then runs the export
  private exportAll(exportFn: () => void): void {
    this.buyerService.getAll().subscribe({
      next: (data: Buyer[]) => {
        this.allBuyers = data;
        setTimeout(exportFn); // wait until Angular renders the export table
      },
      error: () => this.showMessage('There was an error exporting the buyers. Please try again.')
    });
  }

  exportToExcel(): void {
    const fileName = GLOBAL_CONFIG.infoFileName + this.commonService.getCompleteFormattedDate() + '.xls';
    this.exportAll(() => this.exportService.exportTableToExcel('tblBuyersExport', fileName));
  }

  exportToPDF(): void {
    const fileName = GLOBAL_CONFIG.infoFileName + this.commonService.getCompleteFormattedDate() + '.pdf';
    this.exportAll(() => this.exportService.exportTableToPDF('tblBuyersExport', fileName));
  }

  private showMessage(message: string): void {
    this.messageService.showMessage = true;
    this.messageService.message = message;
  }

  closeMessage(): void {
    this.messageService.showMessage = false;
  }
}
