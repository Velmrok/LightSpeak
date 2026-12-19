import { Component, input } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { CategorySettings } from '../../../models/settings';
import { MatIcon } from '@angular/material/icon';


@Component({
  imports: [RouterOutlet, TranslocoDirective, RouterLink, RouterLinkActive, MatIcon],
  selector: 'app-settings-view',
  styleUrl: './settings-view.component.scss',
  templateUrl: './settings-view.component.html',
})
export class SettingsViewComponent {

  public categories = input.required<CategorySettings[]>();
  public titleKey = input('settings.title');
}
