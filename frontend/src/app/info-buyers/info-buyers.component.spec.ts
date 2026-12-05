import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient, withInterceptorsFromDi, withFetch } from '@angular/common/http';

import { InfoBuyersComponent } from './info-buyers.component';
import { PagerComponent } from '../pager/pager.component';

describe('InfoBuyersComponent', () => {
  let component: InfoBuyersComponent;
  let fixture: ComponentFixture<InfoBuyersComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [InfoBuyersComponent],
      imports: [PagerComponent],
      providers: [
        InfoBuyersComponent,
        provideHttpClient(withInterceptorsFromDi(), withFetch()), provideHttpClientTesting() 
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(InfoBuyersComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
