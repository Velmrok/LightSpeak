import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { computed, inject, Injectable, Service, signal } from '@angular/core';
import { catchError, map, Observable, of, retry, switchMap, tap, throwError, timer } from 'rxjs';
import { User } from '../models/user';
import { LoginCredentials, RegisterCredentials } from '../models/auth';
import { TranslocoService } from '@jsverse/transloco';
import { ApiResponse } from '../models/api.response';



@Service()
export class AuthService {
  private http = inject(HttpClient);
  private transloco = inject(TranslocoService);

  private user = signal<User | null>(null);
  public readonly isLoggedIn = computed(() => this.user() !== null);

  public loadUser(): Observable<User | null> {
    return this.http.get<ApiResponse<User>>('/api/profile/me').pipe(
      retry({
        count: 2,
        delay: (err: HttpErrorResponse) =>
          err.status === 404 ? timer(1000) : throwError(() => err),
      }),
      map((response) => ({
        ...response.data,
        avatarUrl: response.data.avatarUrl || '/images/default-avatar.svg',
      })),
      tap((data) => {
        this.user.set(data);
        this.transloco.setActiveLang(data.language);
      }),

      catchError(() => {
        this.user.set(null);
        return of(null);
      }),
    );
  }

  public getUser(): User | null {
    return this.user();
  }

  public login(creds: LoginCredentials): Observable<User | null> {
    return this.http.post<void>('/api/login', creds, { withCredentials: true }).pipe(
      switchMap(() => this.loadUser()),
    );
  }
  public logout(): Observable<void> {
    console.log('Logging out...');
    return this.http.post<void>('/api/logout', {}, { withCredentials: true }).pipe(
      tap(() => {
        this.clear();
      }),
    );
  }
  public register(creds: RegisterCredentials): Observable<User | null> {
    return this.http
      .post<void>('/api/register', creds)
      .pipe(switchMap(() => this.loadUser()));
  }

  public clear(): void {
    this.user.set(null);
  }
}