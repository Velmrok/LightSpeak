import { DialogRef } from '@angular/cdk/dialog';
import { Component, inject, input } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';

@Component({
  selector: 'app-modal-shell',
  imports: [TranslocoDirective],
  templateUrl: './modal-shell.component.html',
  styleUrl: './modal-shell.component.scss',
  host: { '[style.width]': 'width()' },
})
export class ModalShellComponent {
  private dialogRef = inject(DialogRef);

  public readonly title = input.required<string>();
  public readonly width = input('300px');

  protected close(): void {
    this.dialogRef.close();
  }
} 