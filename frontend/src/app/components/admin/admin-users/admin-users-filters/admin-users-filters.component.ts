import { Component, inject } from '@angular/core';
import { outputFromObservable } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { TranslocoDirective } from '@jsverse/transloco';
import { debounceTime, distinctUntilChanged, map } from 'rxjs';
import { AdminUserSortBy, AdminUserStatus, SortDir } from '../../../../models/admin.panel';

export interface AdminUsersFilters {
  search: string;
  status: AdminUserStatus;
  createdFrom: string;
  createdTo: string;
  sortBy: AdminUserSortBy;
  sortDir: SortDir;
}

export const DEFAULT_ADMIN_USERS_FILTERS: AdminUsersFilters = {
  search: '',
  status: 'active',
  createdFrom: '',
  createdTo: '',
  sortBy: 'createdAt',
  sortDir: 'desc',
};

@Component({
  imports: [ReactiveFormsModule, TranslocoDirective],
  selector: 'app-admin-users-filters',
  styleUrl: './admin-users-filters.component.scss',
  templateUrl: './admin-users-filters.component.html',
})
export class AdminUsersFiltersComponent {
  private fb = inject(NonNullableFormBuilder);

  protected readonly statuses: AdminUserStatus[] = ['active', 'deleted', 'all'];
  protected readonly sortFields: AdminUserSortBy[] = ['createdAt', 'username', 'email', 'deletedAt'];

  protected form = this.fb.group({ ...DEFAULT_ADMIN_USERS_FILTERS });

  public filtersChange = outputFromObservable(
    this.form.valueChanges.pipe(
      debounceTime(300),
      map((): AdminUsersFilters => this.form.getRawValue()),
      distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
    )
  );

  protected toggleSortDir(): void {
    const control = this.form.controls.sortDir;
    control.setValue(control.value === 'asc' ? 'desc' : 'asc');
  }

  protected reset(): void {
    this.form.reset();
  }
}
