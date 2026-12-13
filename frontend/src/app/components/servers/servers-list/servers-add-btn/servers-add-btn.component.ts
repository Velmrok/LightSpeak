import { Component, inject } from '@angular/core';
import { Dialog } from '@angular/cdk/dialog';
import { ServersCreateFormComponent } from '../../servers-create-form/servers-create-form.component';

@Component({
  imports: [],
  selector: 'app-servers-add-btn',
  styleUrl: './servers-add-btn.component.scss',
  templateUrl: './servers-add-btn.component.html',
})
export class ServersAddBtnComponent {
  private dialog = inject(Dialog);

  public openCreateForm(): void {
    this.dialog.open(ServersCreateFormComponent, { backdropClass: 'app-backdrop' });
  }
}