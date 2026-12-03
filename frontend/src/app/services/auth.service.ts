import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { GLOBAL_CONFIG } from '../config/config.global';

const TOKEN_KEY = 'sellers.token';
const EXPIRES_KEY = 'sellers.expiresAt';
const ROLE_KEY = 'sellers.role';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  public loggedIn: boolean = false;

  constructor(private http: HttpClient) {}

  login(username: string, password: string): Observable<any> {
    const url = `${GLOBAL_CONFIG.apiBaseUrl}users/login`;
    return this.http.post<any>(url, { userName: username, password: password }).pipe(
      tap(response => {
        sessionStorage.setItem(TOKEN_KEY, response.token);
        sessionStorage.setItem(EXPIRES_KEY, response.expiresAt);
        sessionStorage.setItem(ROLE_KEY, response.role);
        this.loggedIn = true;
      })
    );
  }

  logout() {
    sessionStorage.removeItem(TOKEN_KEY);
    sessionStorage.removeItem(EXPIRES_KEY);
    sessionStorage.removeItem(ROLE_KEY);
    this.loggedIn = false;
  }

  // Returns the token only if it exists and has not expired
  getToken(): string | null {
    if (typeof sessionStorage === 'undefined') {
      return null; // Server-side rendering: no browser storage
    }

    const token = sessionStorage.getItem(TOKEN_KEY);
    const expiresAt = sessionStorage.getItem(EXPIRES_KEY);

    if (!token || !expiresAt || new Date(expiresAt) <= new Date()) {
      return null;
    }

    return token;
  }

  isLoggedIn() {
    return this.getToken() !== null;
  }

  isAdmin(): boolean {
    return this.isLoggedIn() && sessionStorage.getItem(ROLE_KEY) === 'Admin';
  }
}