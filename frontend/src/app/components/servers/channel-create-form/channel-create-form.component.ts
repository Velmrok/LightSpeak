import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { TranslocoDirective } from '@jsverse/transloco';
import { finalize } from 'rxjs';
import { ChannelService } from '../../../services/channel-service';
import { ModalShellComponent } from '../../modal-shell/modal-shell.component';
import { Router } from '@angular/router';

export interface ChannelCreateFormData {
  serverId: string;
}

@Component({
  selector: 'app-channel-create-form',
  imports: [ReactiveFormsModule, TranslocoDirective, ModalShellComponent],
  templateUrl: './channel-create-form.component.html',
  styleUrl: './channel-create-form.component.scss',
})
export class ChannelCreateFormComponent {
  private dialogRef = inject(DialogRef);
  private data = inject<ChannelCreateFormData>(DIALOG_DATA);
  private formBuilder = inject(FormBuilder);
  private channelService = inject(ChannelService);
  private router = inject(Router);
  protected form = this.formBuilder.group({
    name: ['', Validators.required],
  });
  protected loading = signal(false);
  protected error = signal<string | null>(null);

  protected submit(): void {
    if (this.form.invalid) return;

    this.loading.set(true);
    this.error.set(null);
    const name = this.form.getRawValue().name ?? '';
    this.channelService.createChannel(name, this.data.serverId)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (data) => {
          const id = data.id;
          if (id) this.router.navigateByUrl(`/servers/${this.data.serverId}/${id}`);
          this.dialogRef.close(true);}
          ,
        error: () => this.error.set('channels.create.error'),
      });
  }

  protected closeModal(): void {
    this.dialogRef.close();
  }
}