import { Component,  inject, signal } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ServersService } from '../../../services/servers-service';

@Component({
  selector: 'app-servers-create-form',
  imports: [FormsModule, ReactiveFormsModule, MatDialogModule],
  templateUrl: './servers-create-form.component.html',
  styleUrl: './servers-create-form.component.scss',
})
export class ServersCreateFormComponent {
  private dialogRef = inject(MatDialogRef<ServersCreateFormComponent>);
  private formBuilder = inject(FormBuilder);
  private serversService = inject(ServersService);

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
    this.serversService.create({ name }).subscribe({
      next: () => {
        this.dialogRef.close(true);
        this.error.set(null);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Nie udało się utworzyć serwera');
        this.loading.set(false);
      },
    });
  }
  public closeModal() : void {
    this.dialogRef.close();
  }
}
