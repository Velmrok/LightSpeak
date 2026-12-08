import { Component, inject} from '@angular/core';
import { AuthService } from '../../services/auth-service';
import { HomeService } from '../../services/home-service';
import { toSignal } from '@angular/core/rxjs-interop';
import { ServersListComponent } from '../servers/servers-list/servers-list.component';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-header',
  imports: [ServersListComponent,RouterLink],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss',
})
export class HeaderComponent {
  protected auth = inject(AuthService);
  private homeService = inject(HomeService);
  protected home =  toSignal(this.homeService.getHome());
  private router = inject(Router);

  protected logout(): void {
  this.auth.logout().subscribe({
    next: () => this.router.navigateByUrl('/login'),
    error: () => this.router.navigateByUrl('/login'),
  });
}
}
