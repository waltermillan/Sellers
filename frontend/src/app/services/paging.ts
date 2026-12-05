import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';

export interface Page<T> {
  items: T[];
  totalCount: number;
}

// Requests one page from a list endpoint; the API returns the total in the X-Total-Count header
export function getPage<T>(http: HttpClient, url: string, page: number, pageSize: number): Observable<Page<T>> {
  return http.get<T[]>(url, { params: { page, pageSize }, observe: 'response' }).pipe(
    map(response => ({
      items: response.body ?? [],
      totalCount: Number(response.headers.get('X-Total-Count') ?? 0)
    }))
  );
}
