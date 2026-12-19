import { Component } from '@angular/core';
import { SettingsViewComponent } from '../../components/settings/settings-view/settings-view.component';
import { CATEGORIES } from './admin-panel.categories';

@Component({
  imports: [SettingsViewComponent],
  selector: 'app-admin-panel-page',
  styleUrl: './admin-panel-page.component.scss',
  templateUrl: './admin-panel-page.component.html',
})
export class AdminPanelPageComponent {
  protected categories = CATEGORIES;
}
