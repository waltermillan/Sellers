import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient, withInterceptorsFromDi, withFetch } from '@angular/common/http';

import { UpdateSalesComponent } from './update-sales.component';

describe('UpdateSalesComponent', () => {
  let component: UpdateSalesComponent;
  let fixture: ComponentFixture<UpdateSalesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [UpdateSalesComponent],
      providers: [
        UpdateSalesComponent,
        provideHttpClient(withInterceptorsFromDi(), withFetch()), provideHttpClientTesting() 
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UpdateSalesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
