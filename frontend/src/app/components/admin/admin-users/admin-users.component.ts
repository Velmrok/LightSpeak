import { Component, computed, inject, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterOutlet } from '@angular/router';
import { AdminUsersQuery } from '../../../models/admin.panel';
import { AdminPanelService } from '../../../services/admin-panel.service';
import { AdminUsersFilters, AdminUsersFiltersComponent, DEFAULT_ADMIN_USERS_FILTERS } from './admin-users-filters/admin-users-filters.component';
import { AdminUsersListComponent } from './admin-users-list/admin-users-list.component';

@Component({
  imports: [AdminUsersFiltersComponent, AdminUsersListComponent, RouterOutlet],
  selector: 'app-admin-users',
  styleUrl: './admin-users.component.scss',
  templateUrl: './admin-users.component.html',
})
export class AdminUsersComponent {
  private adminPanelService = inject(AdminPanelService);

  private filters = signal<AdminUsersFilters>(DEFAULT_ADMIN_USERS_FILTERS);
  protected page = signal(1);
  protected pageSize = signal(10);
  protected detailsOpen = signal(false);

  private query = computed<AdminUsersQuery>(() => {
    const f = this.filters();
    
return {
      search: f.search.trim(),
      status: f.status,
      createdFrom: f.createdFrom ? `${f.createdFrom}T00:00:00` : undefined,
      createdTo: f.createdTo ? `${f.createdTo}T23:59:59.999` : undefined,
      sortBy: f.sortBy,
      sortDir: f.sortDir,
      page: this.page(),
      pageSize: this.pageSize(),
    };
  });

  protected download = rxResource({
    stream: () => this.adminPanelService.fetchUsers(),
  });
  protected users = computed(()=>this.adminPanelService.getUsers(this.query()));

  protected onFiltersChange(filters: AdminUsersFilters): void {
    this.filters.set(filters);
    this.page.set(1);
  }

  protected onDetailsClosed(): void {
    this.detailsOpen.set(false);
    this.download.reload();
  }
}
