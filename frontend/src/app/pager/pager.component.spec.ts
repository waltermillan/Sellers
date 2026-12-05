import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PagerComponent } from './pager.component';

describe('PagerComponent', () => {
  let fixture: ComponentFixture<PagerComponent>;
  let component: PagerComponent;

  const render = (page: number, totalCount: number) => {
    component.page = page;
    component.pageSize = 10;
    component.totalCount = totalCount;
    component.label = 'sellers';
    fixture.detectChanges();
    return fixture.nativeElement as HTMLElement;
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({ imports: [PagerComponent] }).compileComponents();
    fixture = TestBed.createComponent(PagerComponent);
    component = fixture.componentInstance;
  });

  it('is hidden when everything fits in one page', () => {
    expect(render(1, 8).querySelector('button')).toBeNull();
  });

  it('shows the current page, the total pages and the total records', () => {
    expect(render(2, 25).textContent).toContain('Page 2 of 3 (25 sellers)');
  });

  it('emits the next page and disables Previous on the first page', () => {
    const element = render(1, 25);
    const [previous, next] = Array.from(element.querySelectorAll('button'));
    let emitted = 0;
    component.pageChange.subscribe(page => (emitted = page));

    next.click();

    expect(emitted).toBe(2);
    expect(previous.disabled).toBeTrue();
  });
});
