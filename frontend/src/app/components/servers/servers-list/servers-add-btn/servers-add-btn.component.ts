import { Component, inject } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { ServersCreateFormComponent } from '../../servers-create-form/servers-create-form.component';


@Component({
  imports: [],
  selector: 'app-servers-add-btn',
  styleUrl: './servers-add-btn.component.scss',
  templateUrl: './servers-add-btn.component.html',
})
export class ServersAddBtnComponent {
  private dialog = inject(MatDialog);

  public openCreateForm() : void {
    this.dialog.open(ServersCreateFormComponent);
  }
}
