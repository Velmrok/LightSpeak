import { Component, inject, input } from '@angular/core';
import { Dialog } from '@angular/cdk/dialog';
import {
  ChannelCreateFormComponent,
  ChannelCreateFormData,
} from '../../channel-create-form/channel-create-form.component';
import { TranslocoDirective } from '@jsverse/transloco';

@Component({
  selector: 'app-add-channel-button',
  templateUrl: './add-channel-button.component.html',
  styleUrl: './add-channel-button.component.scss',
  imports: [TranslocoDirective],
})
export class AddChannelButtonComponent {
  private dialog = inject(Dialog);

  public serverId = input.required<string>();

  protected open(): void {
    this.dialog.open<boolean, ChannelCreateFormData>(ChannelCreateFormComponent, {
      data: { serverId: this.serverId() },
      backdropClass: 'app-backdrop',
    });
  }
}