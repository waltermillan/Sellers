import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { Product } from '../models/product.model';
import { GLOBAL_CONFIG  } from '../config/config.global';
import { getPage, Page } from './paging';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  products:Product[] = [];

  constructor(private http: HttpClient) { }

  //Get all Products
  getAll():Observable<Product[]>{
    const url = GLOBAL_CONFIG.apiBaseUrl + 'products';
    return this.http.get<Product[]>(url);
  }

  //Get one page of products
  getPage(page: number, pageSize: number): Observable<Page<Product>> {
    return getPage<Product>(this.http, GLOBAL_CONFIG.apiBaseUrl + 'products', page, pageSize);
  }

  //Add new product
  add(product:Product){
    const url = GLOBAL_CONFIG.apiBaseUrl + 'products';
    return this.http.post(url, product);
  }

  //Update a product
  update(product:Product, id:number){
    const url = GLOBAL_CONFIG.apiBaseUrl + 'products/' + id;
    return this.http.put(url, product);
  }

  //Delete a product
  delete(id:number){
    const url = GLOBAL_CONFIG.apiBaseUrl + 'products/' + id;
    return this.http.delete(url);
  }
}
