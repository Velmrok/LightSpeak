import { Component, computed, inject, input } from '@angular/core';
import { AuthService } from '../../../services/auth-service';
import { Router, RouterLink } from '@angular/router';
import { User } from '../../../models/user';
import { TranslocoDirective } from '@jsverse/transloco';
import { MatIcon } from '@angular/material/icon';

@Component({
  imports: [TranslocoDirective, RouterLink, MatIcon],
  selector: 'app-logged-user',
  styleUrl: './logged-user.component.scss',
  templateUrl: './logged-user.component.html',
})
export class LoggedUserComponent {
  protected auth = inject(AuthService);
  public user = input.required<User>(); 
  protected avatarUrl = computed(() => this.user().avatarUrl);

  private router = inject(Router);

  protected logout(): void {
    this.auth.logout().subscribe({
      next: () => {this.router.navigateByUrl('/login');},
      error: () => {this.router.navigateByUrl('/login');},
    });
  }
}
