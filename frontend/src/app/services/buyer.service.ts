import { Injectable } from '@angular/core';
import { Buyer } from '../models/buyer.model';
import { HttpClient } from '@angular/common/http';
import { GLOBAL_CONFIG  } from '../config/config.global';
import { Observable } from 'rxjs';
import { getPage, Page } from './paging';

@Injectable({
  providedIn: 'root'
})
export class BuyerService {

  constructor(private http: HttpClient) { }

  getAll(){
    const url = GLOBAL_CONFIG.apiBaseUrl + 'buyers';
    return this.http.get<Buyer[]>(url);
  }

  getPage(page: number, pageSize: number): Observable<Page<Buyer>> {
    return getPage<Buyer>(this.http, GLOBAL_CONFIG.apiBaseUrl + 'buyers', page, pageSize);
  }

  add(buyer:Buyer){
    const url = GLOBAL_CONFIG.apiBaseUrl + 'buyers';
    return this.http.post(url, buyer);
  }

  update(buyer:Buyer, id:number){
    const url = GLOBAL_CONFIG.apiBaseUrl + 'buyers/' + id;
    return this.http.put(url, buyer);
  }

  delete(id:number){
    const url = GLOBAL_CONFIG.apiBaseUrl + 'buyers/' + id;
    return this.http.delete(url);
  }
}
