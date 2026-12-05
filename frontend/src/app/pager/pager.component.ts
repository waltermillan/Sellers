import { Component, EventEmitter, Input, Output } from '@angular/core';
import { NgIf } from '@angular/common';

// Previous / Next navigation for lists paged by the API (total from the X-Total-Count header).
// Hidden when everything fits in one page.
@Component({
  selector: 'app-pager',
  standalone: true,
  imports: [NgIf],
  template: `
    <div class="d-flex justify-content-center align-items-center gap-2 my-2" *ngIf="totalCount > pageSize">
      <button type="button" class="btn btn-outline-primary btn-sm" (click)="goTo(page - 1)" [disabled]="page <= 1">Previous</button>
      <span>Page {{ page }} of {{ totalPages }} ({{ totalCount }} {{ label }})</span>
      <button type="button" class="btn btn-outline-primary btn-sm" (click)="goTo(page + 1)" [disabled]="page >= totalPages">Next</button>
    </div>
  `
})
export class PagerComponent {
  @Input() page = 1;
  @Input() pageSize = 10;
  @Input() totalCount = 0;
  @Input() label = 'records';
  @Output() pageChange = new EventEmitter<number>();

  get totalPages(): number {
    return Math.max(1, Math.ceil(this.totalCount / this.pageSize));
  }

  goTo(page: number): void {
    if (page >= 1 && page <= this.totalPages && page !== this.page) {
      this.pageChange.emit(page);
    }
  }
}
