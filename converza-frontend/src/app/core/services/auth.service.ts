import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ApiResponse,
  LoggedUser,
  LoginRequest,
  LogoutRequest,
} from '../models';

const TOKEN_KEY = 'converza_token';
const USER_KEY = 'converza_user';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  private readonly currentUserSubject = new BehaviorSubject<LoggedUser | null>(
    this.getUser()
  );

  /** Observable of the currently logged-in user (null when logged out). */
  readonly currentUser$ = this.currentUserSubject.asObservable();

  // ------------------------------------------------------------------
  // Public API
  // ------------------------------------------------------------------

  login(
    email: string,
    password: string,
    deviceToken?: string
  ): Observable<ApiResponse<LoggedUser>> {
    const body: LoginRequest = { email, password };
    if (deviceToken) {
      body.deviceToken = deviceToken;
    }

    return this.http
      .post<ApiResponse<LoggedUser>>(
        `${environment.apiUrl}/account/login`,
        body
      )
      .pipe(
        tap((response) => {
          if (response.isSuccess && response.result) {
            this.storeSession(response.result);
          }
        })
      );
  }

  logout(): Observable<ApiResponse<string>> {
    const user = this.getUser();
    const body: LogoutRequest = {
      userId: user?.userId ?? 0,
      callerAppType: 0, // 0 = web
    };

    return this.http
      .post<ApiResponse<string>>(
        `${environment.apiUrl}/account/logout`,
        body
      )
      .pipe(
        tap(() => {
          this.clearSession();
        })
      );
  }

  /** Force-clear session without calling the server (e.g. on 401 or ForceLogout). */
  forceLogout(): void {
    this.clearSession();
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return localStorage.getItem(TOKEN_KEY);
  }

  getUser(): LoggedUser | null {
    const json = localStorage.getItem(USER_KEY);
    if (!json) {
      return null;
    }
    try {
      return JSON.parse(json) as LoggedUser;
    } catch {
      return null;
    }
  }

  isLoggedIn(): boolean {
    const token = this.getToken();
    if (!token) {
      return false;
    }
    const user = this.getUser();
    if (!user?.validTo) {
      return false;
    }
    return new Date(user.validTo) > new Date();
  }

  // ------------------------------------------------------------------
  // Private helpers
  // ------------------------------------------------------------------

  private storeSession(user: LoggedUser): void {
    localStorage.setItem(TOKEN_KEY, user.token);
    localStorage.setItem(USER_KEY, JSON.stringify(user));
    this.currentUserSubject.next(user);
  }

  private clearSession(): void {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    this.currentUserSubject.next(null);
  }
}
