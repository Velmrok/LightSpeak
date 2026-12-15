import { Component, inject, signal } from '@angular/core';
import { DmListComponent } from '../../components/home/dm-list/dm-list.component';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { HomeService } from '../../services/home-service';
import { filter } from 'rxjs/internal/operators/filter';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

@Component({
  imports: [DmListComponent, RouterOutlet],
  selector: 'app-home-page',
  styleUrl: './home-page.scss',
  templateUrl: './home-page.html',
})
export class HomePage {
  constructor() {
    const state = inject(HomeService);
    inject(Router).events.pipe(
      filter((e) => e instanceof NavigationEnd),
      filter((e) => e.urlAfterRedirects.startsWith('/home/')),
      takeUntilDestroyed(),
    ).subscribe((e) => state.lastUrl.set(e.urlAfterRedirects));
  }
}
