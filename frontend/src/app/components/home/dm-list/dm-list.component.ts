import { Component, computed, inject } from '@angular/core';
import { DmService } from '../../../services/dm.service';
import { TranslocoDirective } from '@jsverse/transloco';

@Component({
  imports: [TranslocoDirective],
  selector: 'app-dm-list',
  styleUrl: './dm-list.component.scss',
  templateUrl: './dm-list.component.html',
})
export class DmListComponent {
  protected dmService = inject(DmService);  

}
