import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { InfoSellersComponent } from './info-sellers/info-sellers.component';
import { AddSellersComponent } from './add-sellers/add-sellers.component';
import { UpdateSellersComponent } from './update-sellers/update-sellers.component';
import { DeleteSellersComponent } from './delete-sellers/delete-sellers.component';

import { InfoBuyersComponent } from './info-buyers/info-buyers.component';
import { AddBuyersComponent } from './add-buyers/add-buyers.component';
import { UpdateBuyersComponent } from './update-buyers/update-buyers.component';
import { DeleteBuyersComponent } from './delete-buyers/delete-buyers.component';

import { InfoProductsComponent } from './info-products/info-products.component';
import { AddProductsComponent } from './add-products/add-products.component';
import { UpdateProductsComponent } from './update-products/update-products.component';
import { DeleteProductsComponent } from './delete-products/delete-products.component';

import { InfoSalesComponent } from './info-sales/info-sales.component';
import { AddSalesComponent } from './add-sales/add-sales.component';

import { UpdateSalesComponent } from './update-sales/update-sales.component';
import { DeleteSalesComponent } from './delete-sales/delete-sales.component';

import { InfoSalesProcessedComponent } from './info-sales-processed/info-sales-processed.component';
import { InfoSalesHistoricComponent } from './info-sales-historic/info-sales-historic.component';

import { InfoUsersComponent } from './info-users/info-users.component';

import { LoginComponent } from './login/login.component';
import { PrincipalComponent } from './principal/principal.component';
import { authGuard } from './services/auth.guard';

const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'principal', component: PrincipalComponent, canActivate: [authGuard] },
  { path: 'info-sellers', component: InfoSellersComponent, canActivate: [authGuard] },
  { path: 'add-sellers', component: AddSellersComponent, canActivate: [authGuard] },
  { path: 'update-sellers', component: UpdateSellersComponent, canActivate: [authGuard] },
  { path: 'delete-sellers', component: DeleteSellersComponent, canActivate: [authGuard] },
  { path: 'info-buyers', component: InfoBuyersComponent, canActivate: [authGuard] },
  { path: 'add-buyers', component: AddBuyersComponent, canActivate: [authGuard] },
  { path: 'update-buyers', component: UpdateBuyersComponent, canActivate: [authGuard] },
  { path: 'delete-buyers', component: DeleteBuyersComponent, canActivate: [authGuard] },
  { path: 'info-products', component: InfoProductsComponent, canActivate: [authGuard] },
  { path: 'add-products', component: AddProductsComponent, canActivate: [authGuard] },
  { path: 'update-products', component: UpdateProductsComponent, canActivate: [authGuard] },
  { path: 'delete-products', component: DeleteProductsComponent, canActivate: [authGuard] },
  { path: 'info-sales', component: InfoSalesComponent, canActivate: [authGuard] },
  { path: 'add-sales', component: AddSalesComponent, canActivate: [authGuard] },
  { path: 'update-sales', component: UpdateSalesComponent, canActivate: [authGuard] },
  { path: 'delete-sales', component: DeleteSalesComponent, canActivate: [authGuard] },
  { path: 'info-users', component: InfoUsersComponent, canActivate: [authGuard] },
  { path: 'info-sales-processed', component: InfoSalesProcessedComponent, canActivate: [authGuard] },
  { path: 'info-sales-historic', component: InfoSalesHistoricComponent, canActivate: [authGuard] },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
