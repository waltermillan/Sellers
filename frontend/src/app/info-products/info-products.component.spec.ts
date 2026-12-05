import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient, withInterceptorsFromDi, withFetch } from '@angular/common/http';

import { InfoProductsComponent } from './info-products.component';
import { PagerComponent } from '../pager/pager.component';

describe('InfoProductsComponent', () => {
  let component: InfoProductsComponent;
  let fixture: ComponentFixture<InfoProductsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [InfoProductsComponent],
      imports: [PagerComponent],
      providers: [
        InfoProductsComponent,
        provideHttpClient(withInterceptorsFromDi(), withFetch()), provideHttpClientTesting() 
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(InfoProductsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
