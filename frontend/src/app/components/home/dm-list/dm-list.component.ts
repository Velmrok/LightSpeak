import { Component, computed, inject } from '@angular/core';
import { DmService } from '../../../services/dm.service';
import { TranslocoDirective } from '@jsverse/transloco';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  imports: [TranslocoDirective, RouterLink,RouterLinkActive],
  selector: 'app-dm-list',
  styleUrl: './dm-list.component.scss',
  templateUrl: './dm-list.component.html',
})
export class DmListComponent {
  protected dmService = inject(DmService);  


   public trimmedPreviewMessage(dm: string): string {
      return dm.substring(0, 7);
  }
}
