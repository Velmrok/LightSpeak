import { Routes } from '@angular/router';
import { HomePage } from './pages/home-page/home-page';
import { ServerPage } from './pages/server-page/server-page';
import { AuthPageComponent } from './pages/auth-page/auth-page.component';


export const routes: Routes = [
{ path: '', pathMatch: 'full', redirectTo: 'home' },
{ path: 'login', component: AuthPageComponent, data: { mode: 'login', chrome: false } },
  { path: 'register', component: AuthPageComponent, data: { mode: 'register', chrome: false } },
  { path: 'home', component: HomePage },
  { path: 'servers/:serverId', component: ServerPage },
];
