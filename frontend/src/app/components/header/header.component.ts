import { Component, inject} from '@angular/core';
import { AuthService } from '../../services/auth-service';
import { HomeService } from '../../services/home-service';
import { rxResource,  } from '@angular/core/rxjs-interop';
import { ServersListComponent } from '../servers/servers-list/servers-list.component';
import { LoggedUserComponent } from './logged-user/logged-user.component';

@Component({
  selector: 'app-header',
  imports: [ServersListComponent, LoggedUserComponent],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss',
})
export class HeaderComponent {
  protected auth = inject(AuthService);
  private homeService = inject(HomeService);
  protected home = rxResource({
    params: () => this.auth.isLoggedIn() || undefined,
    stream: () => this.homeService.getHome(),
  });

}
