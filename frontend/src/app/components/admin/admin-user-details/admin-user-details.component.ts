import { Component, computed, inject, input } from '@angular/core';
import { DatePipe, DecimalPipe, UpperCasePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { rxResource } from '@angular/core/rxjs-interop';
import { TranslocoDirective } from '@jsverse/transloco';
import { AdminPanelService } from '../../../services/admin-panel.service';
import { MatIcon } from '@angular/material/icon';
import { Dialog } from '@angular/cdk/dialog';
import { AuthService } from '../../../services/auth-service';
import { AdminUserDeleteDialogComponent, AdminUserDeleteDialogData } from './admin-user-delete-dialog/admin-user-delete-dialog.component';
import { Router } from '@angular/router';

@Component({
  imports: [TranslocoDirective, DatePipe, DecimalPipe, UpperCasePipe, MatIcon],
  selector: 'app-admin-user-details',
  styleUrl: './admin-user-details.component.scss',
  templateUrl: './admin-user-details.component.html',
})
export class AdminUserDetailsComponent {
  private adminPanelService = inject(AdminPanelService);
  private dialog = inject(Dialog);
  private auth = inject(AuthService);
  private router = inject(Router);

  public userId = input.required<string>();

  protected details = rxResource({
    params: () => this.userId(),
    stream: ({ params }) => this.adminPanelService.getUserDetails(params),
  });

  protected notFound = computed(() => {
    const error = this.details.error();
    
return error instanceof HttpErrorResponse && error.status === 404;
  });

  protected canDelete = computed(() => {
    const user = this.details.value();
    
return !!user && !user.isDeleted && user.id !== this.auth.getUser()?.id;
  });
  protected canEdit = computed(() => {
    const user = this.details.value();
    
return !!user && !user.isDeleted;
  });

  protected navigateToEdit(): void {
    const user = this.details.value();
    if (!user) return;
    this.router.navigate(['/admin/users', user.id, 'edit']);
  }

  protected openDeleteDialog(): void {
    const user = this.details.value();
    if (!user) return;

    this.dialog
      .open<boolean, AdminUserDeleteDialogData>(AdminUserDeleteDialogComponent, {
        backdropClass: 'app-backdrop',
        data: { userId: user.id, username: user.username },
      })
      .closed.subscribe((deleted) => {
        if (!deleted) return;
        this.details.update((u) => u && { ...u, isDeleted: true, deletedAt: new Date().toISOString(), roles: [] });
      });
  }
}
