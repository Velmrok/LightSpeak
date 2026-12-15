import { Component,  inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ServersService } from '../../../services/servers-service';
import { finalize } from 'rxjs/internal/operators/finalize';
import { TranslocoDirective } from '@jsverse/transloco';
import { DialogRef } from '@angular/cdk/dialog';
import { ModalShellComponent } from '../../modal-shell/modal-shell.component';
import { Router } from '@angular/router';

@Component({
  selector: 'app-servers-create-form',
  imports: [ReactiveFormsModule, TranslocoDirective, ModalShellComponent],
  templateUrl: './servers-create-form.component.html',
  styleUrl: './servers-create-form.component.scss',
})
export class ServersCreateFormComponent {
  private dialogRef = inject(DialogRef<boolean>);
  private formBuilder = inject(FormBuilder);
  private serversService = inject(ServersService);
  private router = inject(Router);

  protected serverName: string = '';
  protected form = this.formBuilder.group({
    name: ['', Validators.required],
  });
  protected loading = signal(false);
  protected error = signal<string | null>(null);

  public submit(): void {
    if (this.form.invalid) return;

    this.loading.set(true);
    this.error.set(null);
    const name = this.form.getRawValue().name ?? '';
    this.serversService.create({ name })
    .pipe(finalize(() => this.loading.set(false)))
    .subscribe({
      next: (response) => {
        const id = response.data?.serverId;
        if (id) this.router.navigateByUrl(`/servers/${id}`);
        this.dialogRef.close(true);
        this.error.set(null);
      },
      error: () => {
        this.error.set('servers.create.error');
      },
    });
  }
  public closeModal() : void {
    this.dialogRef.close();
  }
}
