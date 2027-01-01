import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { computed, inject, Service, signal } from '@angular/core';
import { catchError, map, Observable, of, retry, switchMap, tap, throwError, timer } from 'rxjs';
import { GlobalRole, User } from '../models/user';
import { LoginCredentials, RegisterCredentials } from '../models/auth';
import { TranslocoService } from '@jsverse/transloco';
import { ApiResponse } from '../models/api.response';
import { HubConnectionService } from './realtime/hub-connection.service';



@Service()
export class AuthService {
  private http = inject(HttpClient);
  private transloco = inject(TranslocoService);
  private hub = inject(HubConnectionService);
  private user = signal<User | null>(null);
  public readonly isLoggedIn = computed(() => this.user() !== null);
  public readonly roles = computed(() => this.user()?.roles ?? []);
  public readonly isAdmin = computed(() => this.hasRole('admin'));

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

  public hasRole(...roles: GlobalRole[]): boolean {
    return roles.some((role) => this.roles().includes(role));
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

    return this.http.post<void>('/api/logout', {}, { withCredentials: true }).pipe(
      tap(() => {
        this.clear();
        this.hub.stop();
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