import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { SaleDTO } from '../models/saleDTO.model';
import { GLOBAL_CONFIG  } from '../config/config.global';
import { map } from 'rxjs/operators';
import { getPage, Page } from './paging';

@Injectable({
  providedIn: 'root'
})
export class SaleDTOService {

  sales:SaleDTO[] = [];

  constructor(private http: HttpClient) { }


  getAll(): Observable<SaleDTO[]> {
    const url = GLOBAL_CONFIG.apiBaseUrl + 'sales/dto';

    return this.http.get<SaleDTO[]>(url, { observe: 'response' }).pipe(
      map(response => response.body ?? [])
    );
  }

  // One page of sales, newest first (the API sorts them)
  getPage(page: number, pageSize: number): Observable<Page<SaleDTO>> {
    return getPage<SaleDTO>(this.http, GLOBAL_CONFIG.apiBaseUrl + 'sales/dto', page, pageSize);
  }
}
