import { Component, inject} from '@angular/core';
import { AuthService } from '../../services/auth-service';
import { HomeService } from '../../services/home-service';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { ServersListComponent } from '../servers/servers-list/servers-list.component';
import { Router, RouterLink } from '@angular/router';
import { switchMap } from 'rxjs/internal/operators/switchMap';
import { of } from 'rxjs';

@Component({
  selector: 'app-header',
  imports: [ServersListComponent,RouterLink],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss',
})
export class HeaderComponent {
  protected auth = inject(AuthService);
  private homeService = inject(HomeService);
  protected home = toSignal(
    toObservable(this.auth.isLoggedIn).pipe(
      switchMap((loggedIn) => (loggedIn ? this.homeService.getHome() : of(undefined))),
    ),
  );
  private router = inject(Router);

  protected logout(): void {
    this.auth.logout().subscribe({
      next: () => this.router.navigateByUrl('/login'),
      error: () => this.router.navigateByUrl('/login'),
    });
  }
}
