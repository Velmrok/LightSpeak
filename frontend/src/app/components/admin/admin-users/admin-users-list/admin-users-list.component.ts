import { Component, computed, input, model } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { AdminUserListItem, PagedResponse } from '../../../../models/admin.panel';

@Component({
  imports: [TranslocoDirective, DatePipe, RouterLink],
  selector: 'app-admin-users-list',
  styleUrl: './admin-users-list.component.scss',
  templateUrl: './admin-users-list.component.html',
})
export class AdminUsersListComponent {
  public data = input<PagedResponse<AdminUserListItem> | undefined>();
  public loading = input(false);
  public error = input(false);

  public page = model(1);
  public pageSize = model(10);

  protected readonly pageSizes = [5, 10, 20];

  protected total = computed(() => this.data()?.total ?? 0);
  protected totalPages = computed(() => Math.max(1, Math.ceil(this.total() / this.pageSize())));
  protected rangeFrom = computed(() => (this.total() === 0 ? 0 : (this.page() - 1) * this.pageSize() + 1));
  protected rangeTo = computed(() => Math.min(this.page() * this.pageSize(), this.total()));

  protected changePageSize(value: string): void {
    this.pageSize.set(Number(value));
    this.page.set(1);
  }

  protected goTo(page: number): void {
    this.page.set(Math.min(Math.max(1, page), this.totalPages()));
  }
}
