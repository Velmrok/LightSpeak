import { Component, computed, inject, input } from '@angular/core';
import { SettingsViewComponent } from '../../components/settings/settings-view/settings-view.component';
import { CATEGORIES } from './server-settings.categories';
import { ServersService } from '../../services/servers-service';
import { rxResource } from '@angular/core/rxjs-interop';
import { HttpErrorResponse } from '@angular/common/http';
import { NotFoundPageComponent } from '../not-found-page/not-found-page.component';


@Component({
  imports: [SettingsViewComponent, NotFoundPageComponent],
  selector: 'app-server-settings-page',
  styleUrl: './server-settings-page.component.scss',
  templateUrl: './server-settings-page.component.html',
})
export class ServerSettingsPageComponent {
  private serversService = inject(ServersService);
  public serverId = input.required<string>();
  protected categories = CATEGORIES;
  public details = rxResource({
    params: () => this.serverId(),
    stream: ({ params: id }) => this.serversService.loadServerDetails(id),
  });
  protected isNotFound = computed(() =>
    (this.details.error() as HttpErrorResponse | undefined)?.status === 404
  );
  


}
