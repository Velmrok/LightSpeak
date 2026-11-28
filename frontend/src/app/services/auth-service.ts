import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { computed, inject,Service, signal } from '@angular/core';
import { catchError, Observable, of, retry, tap, throwError, timer } from 'rxjs';
import { User } from '../models/user';

@Service()
export class AuthService {
  private http = inject(HttpClient);


  private user = signal<User | null>(null);
  public readonly isLoggedIn = computed(() => this.user() !== null);

  public loadUser() : Observable<User | null> {
  return this.http.get<User>('/api/profile/me').pipe(
    retry({
      count: 2,
      delay: (err : HttpErrorResponse) => err.status === 404 ? timer(1000) : throwError(() => err),
    }),
    tap((user) => this.user.set(user)),
    catchError(() => {
      this.user.set(null);

      return of(null);
    }),
  );
}
public getUser() : User | null {
    return this.user();
  }

  public login() : void{

    window.location.href = '/api/login';
  }

 

  public clear() : void{
    this.user.set(null);
  }
}
