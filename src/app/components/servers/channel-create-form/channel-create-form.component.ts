import { Component, inject, input, signal } from '@angular/core';
import { FormBuilder,   ReactiveFormsModule,  Validators } from '@angular/forms';
import { MatDialogRef, MatDialogContent, MatDialogActions } from '@angular/material/dialog';
import { ChannelService } from '../../../services/channel-service';

@Component({
  imports: [MatDialogContent, ReactiveFormsModule, MatDialogActions],
  selector: 'app-channel-create-form',
  styleUrl: './channel-create-form.component.scss',
  templateUrl: './channel-create-form.component.html',
})
export class ChannelCreateFormComponent {
  protected serverId = input.required<string>();
  private dialogRef = inject(MatDialogRef<ChannelCreateFormComponent>);
  private formBuilder = inject(FormBuilder);
  protected channelService = inject(ChannelService);
  protected channelName: string = '';
  protected form = this.formBuilder.group({
    name: ['', Validators.required],
  });
  protected loading = signal(false);
  protected error = signal<string | null>(null);

  protected submit() : void {
    if (this.form.invalid) return;

    this.loading.set(true);
    this.error.set(null);
    const name = this.form.getRawValue().name ?? '';
    this.channelService.createChannel(name, this.serverId()).subscribe({
      next: () => {
        this.dialogRef.close(true);
        this.error.set(null);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Nie udało się utworzyć kanału');
        this.loading.set(false);
      },
    });
  }
  protected closeModal() : void {
    this.dialogRef.close();
  }
}
