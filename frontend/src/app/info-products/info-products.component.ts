import { Component, OnInit } from '@angular/core';
import { Product } from '../models/product.model';
import { ProductService } from '../services/product.service';
import { MessageService } from '../services/message.service';
import { ExportService } from '../services/export.service';
import { CommonService } from '../services/common.service';
import { GLOBAL_CONFIG } from '../config/config.global';

@Component({
  selector: 'app-info-products',
  templateUrl: './info-products.component.html',
  styleUrl: './info-products.component.css'
})
export class InfoProductsComponent implements OnInit {

  products: Product[] = [];
  allProducts: Product[] = [];
  page = 1;
  readonly pageSize = 10;
  totalCount = 0;

  constructor(private productService: ProductService,
              public messageService: MessageService,
              private exportService: ExportService,
              private commonService: CommonService) {}

  ngOnInit(): void {
    this.loadPage();
  }

  loadPage(): void {
    this.productService.getPage(this.page, this.pageSize).subscribe({
      next: (result) => {
        this.products = result.items;
        this.totalCount = result.totalCount;
      },
      error: () => this.showMessage('There was an error listing products. Please try again.')
    });
  }

  goToPage(page: number): void {
    this.page = page;
    this.loadPage();
  }

  // Loads the whole list into the off-screen export table, then runs the export
  private exportAll(exportFn: () => void): void {
    this.productService.getAll().subscribe({
      next: (data: Product[]) => {
        this.allProducts = data;
        setTimeout(exportFn); // wait until Angular renders the export table
      },
      error: () => this.showMessage('There was an error exporting the products. Please try again.')
    });
  }

  exportToExcel(): void {
    const fileName = GLOBAL_CONFIG.infoFileName + this.commonService.getCompleteFormattedDate() + '.xls';
    this.exportAll(() => this.exportService.exportTableToExcel('tblProductsExport', fileName));
  }

  exportToPDF(): void {
    const fileName = GLOBAL_CONFIG.infoFileName + this.commonService.getCompleteFormattedDate() + '.pdf';
    this.exportAll(() => this.exportService.exportTableToPDF('tblProductsExport', fileName));
  }

  private showMessage(message: string): void {
    this.messageService.showMessage = true;
    this.messageService.message = message;
  }

  closeMessage(): void {
    this.messageService.showMessage = false;
  }
}
