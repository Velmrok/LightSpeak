import { Routes } from '@angular/router';
import { HomePage } from './pages/home-page/home-page';
import { ServerPage } from './pages/server-page/server-page';
import { AuthPageComponent } from './pages/auth-page/auth-page.component';
import { authGuard } from './services/guards/authGuard';
import { NotFoundPageComponent } from './pages/not-found-page/not-found-page.component';

import { ServerIndexComponent } from './components/servers/server-index/server-index.component';
import { serverIndexGuard } from './services/guards/serverIndexGuard';

import { DmChatComponent } from './components/home/chat/chat.component';
import { ServerChatComponent } from './components/servers/chat/chat.component';
import { homeIndexGuard } from './services/guards/homeIndexGuard';
import { FriendsComponent } from './components/home/friends/friends.component';
import { inject } from '@angular/core/primitives/di';
import { HomeService } from './services/home-service';
import { AppShellComponent } from './components/app-shell/app-shell.component';


export const routes: Routes = [

    { path: 'login', component: AuthPageComponent, data: { mode: 'login' } },
    { path: 'register', component: AuthPageComponent, data: { mode: 'register' } },
    {
        path: '', component: AppShellComponent, canActivate: [authGuard], children: [
            { path: '', pathMatch: 'full', redirectTo: 'home' },
            {
                path: 'home', component: HomePage, canActivate: [authGuard], children: [
                    { path: '', pathMatch: 'full', redirectTo: () => inject(HomeService).lastUrl() ?? '/home/friends' },
                    { path: 'friends', component: FriendsComponent },
                    { path: 'dm/:channelId', component: DmChatComponent },
                ]
            },
            {
                path: 'servers/:serverId', component: ServerPage, canActivate: [authGuard], children: [
                    { path: '', component: ServerIndexComponent, canActivate: [serverIndexGuard] },
                    { path: ':channelId', component: ServerChatComponent },
                ]
            },
        ]
    },
    { path: '**', component: NotFoundPageComponent}
];




