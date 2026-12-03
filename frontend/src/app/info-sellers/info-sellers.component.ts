import { Component, OnInit } from '@angular/core';
import { Seller } from '../models/seller.model';
import { SellerService } from '../services/seller.service';
import { MessageService } from '../services/message.service';
import { ExportService } from '../services/export.service';
import { CommonService } from '../services/common.service';
import { GLOBAL_CONFIG } from '../config/config.global';

@Component({
  selector: 'app-info-sellers',
  templateUrl: './info-sellers.component.html',
  styleUrl: './info-sellers.component.css',
})
export class InfoSellersComponent implements OnInit {

  public sellers: Seller[] = [];
  public page = 1;
  public readonly pageSize = 10;
  public totalCount = 0;
  public allSellers: Seller[] = [];

  get totalPages(): number {
    return Math.max(1, Math.ceil(this.totalCount / this.pageSize));
  }

  constructor(
    private sellerService: SellerService,
    public messageService: MessageService,
    private exportService: ExportService,
    private commonService: CommonService
  ) {}

  //////////////////////////////////////////////Methods//////////////////////////////////////////////

  //NgOnInit --> is a hook (lifecycle hook) in Angular that is part of the Lifecycle Hooks.
  //It is executed once Angular has initialized all the properties of a component, ie,
  //when the component's view and data are ready.
  ngOnInit() {
    this.getAllSellers();
  }

  getAllSellers() {
    this.sellerService.getSellersPage(this.page, this.pageSize).subscribe({
      next: (result) => {
        this.sellers = result.items;
        this.totalCount = result.totalCount;
      },
      error: (error) => {
        console.error('Error al cargar vendedores');
        if (error.status === 0) {
          this.messageService.showErrorMessage(
            'Could not connect to the server. Check your Internet connection or try again later.'
          );
        } else {
          this.messageService.showErrorMessage(
            'There was an error listing sellers. Please try again.'
          );
        }
      }
    });
  }

  // Loads the whole list into the off-screen export table, then runs the export
  private exportAll(exportFn: () => void): void {
    this.sellerService.getAllSellers().subscribe({
      next: (data: Seller[]) => {
        this.allSellers = data;
        setTimeout(exportFn); // wait until Angular renders the export table
      },
      error: () => this.messageService.showErrorMessage('There was an error exporting the sellers. Please try again.')
    });
  }

  goToPage(page: number): void {
    if (page < 1 || page > this.totalPages) {
      return;
    }
    this.page = page;
    this.getAllSellers();
  }

  exportToExcel(){
    const fileName = GLOBAL_CONFIG.infoFileName + this.commonService.getCompleteFormattedDate() + '.xls';
    this.exportAll(() => this.exportService.exportTableToExcel('tblSellersExport', fileName));
  }

  exportToPDF(): void {
    const fileName = GLOBAL_CONFIG.infoFileName + this.commonService.getCompleteFormattedDate() + '.pdf';
    this.exportAll(() => this.exportService.exportTableToPDF('tblSellersExport', fileName));
  }

  closeMessage(): void {
    this.messageService.closeMessage();
  }
}
