import { Component, computed, inject, input } from '@angular/core';
import { ActivatedRoute, NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { CategorySettings } from '../../../models/settings';
import { MatIcon } from '@angular/material/icon';
import { toSignal } from '@angular/core/rxjs-interop';
import { filter } from 'rxjs';


@Component({
  imports: [RouterOutlet, TranslocoDirective, RouterLink, RouterLinkActive, MatIcon],
  selector: 'app-settings-view',
  styleUrl: './settings-view.component.scss',
  templateUrl: './settings-view.component.html',
})
export class SettingsViewComponent {
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  public categories = input.required<CategorySettings[]>();
  public titleKey = input('settings.title');

  private navigationEnd = toSignal(
    this.router.events.pipe(filter(e => e instanceof NavigationEnd))
  );

  private innerRoute = computed(() => {
    this.navigationEnd();
    return this.route.firstChild?.firstChild ?? null;
  });

  protected canGoBack = computed(() => this.innerRoute() !== null);

  protected goBack() {
    this.router.navigate(['..'], { relativeTo: this.innerRoute() });
  }
}