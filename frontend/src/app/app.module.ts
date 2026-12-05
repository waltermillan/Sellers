import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { provideHttpClient, withInterceptorsFromDi, withInterceptors, withFetch } from '@angular/common/http';
import { authInterceptor } from './services/auth.interceptor';
import { FormsModule } from '@angular/forms';

import { AppComponent } from './app.component';
import { AppRoutingModule } from './app-routing.module';
import { InfoSellersComponent } from './info-sellers/info-sellers.component';
import { AddSellersComponent } from './add-sellers/add-sellers.component';
import { UpdateSellersComponent } from './update-sellers/update-sellers.component';
import { DeleteSellersComponent } from './delete-sellers/delete-sellers.component';
import { InfoProductsComponent } from './info-products/info-products.component';
import { AddProductsComponent } from './add-products/add-products.component';
import { UpdateProductsComponent } from './update-products/update-products.component';
import { DeleteProductsComponent } from './delete-products/delete-products.component';
import { InfoBuyersComponent } from './info-buyers/info-buyers.component';
import { AddBuyersComponent } from './add-buyers/add-buyers.component';
import { UpdateBuyersComponent } from './update-buyers/update-buyers.component';
import { DeleteBuyersComponent } from './delete-buyers/delete-buyers.component';
import { InfoSalesComponent } from './info-sales/info-sales.component';
import { UpdateSalesComponent } from './update-sales/update-sales.component';
import { AddSalesComponent } from './add-sales/add-sales.component';
import { DeleteSalesComponent } from './delete-sales/delete-sales.component';
import { LoginComponent } from './login/login.component';
import { PrincipalComponent } from './principal/principal.component';
import { InfoUsersComponent } from './info-users/info-users.component';
import { InfoSalesProcessedComponent } from './info-sales-processed/info-sales-processed.component';
import { InfoSalesHistoricComponent } from './info-sales-historic/info-sales-historic.component';
import { PagerComponent } from './pager/pager.component';


@NgModule({
  declarations: [
    AppComponent,
    InfoSellersComponent,
    AddSellersComponent,
    UpdateSellersComponent,
    DeleteSellersComponent,
    InfoProductsComponent,
    AddProductsComponent,
    UpdateProductsComponent,
    DeleteProductsComponent,
    InfoBuyersComponent,
    AddBuyersComponent,
    UpdateBuyersComponent,
    DeleteBuyersComponent,
    InfoSalesComponent,
    UpdateSalesComponent,
    AddSalesComponent,
    DeleteSalesComponent,
    LoginComponent,
    PrincipalComponent,
    InfoUsersComponent,
    InfoSalesProcessedComponent,
	InfoSalesHistoricComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    FormsModule,
    PagerComponent
  ],
  providers: [
    provideHttpClient(withInterceptorsFromDi(), withInterceptors([authInterceptor]), withFetch())
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
