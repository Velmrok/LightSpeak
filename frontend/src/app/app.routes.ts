import { Routes } from '@angular/router';
import { HomePage } from './pages/home-page/home-page';
import { ServerPage } from './pages/server-page/server-page';
import { AuthPageComponent } from './pages/auth-page/auth-page.component';
import { authGuard } from './services/guards/authGuard';
import { NotFoundPageComponent } from './pages/not-found-page/not-found-page.component';


export const routes: Routes = [
{ path: '', pathMatch: 'full', redirectTo: 'home' },
{ path: 'login', component: AuthPageComponent, data: { mode: 'login', chrome: false } },
  { path: 'register', component: AuthPageComponent, data: { mode: 'register', chrome: false } },
  { path: 'home', component: HomePage,canActivate: [authGuard] },
  { path: 'servers/:serverId', component: ServerPage,canActivate: [authGuard] },
  {path: '**', component: NotFoundPageComponent, data: { chrome: false } },
];
