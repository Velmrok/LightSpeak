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
import { FriendsComponent } from './components/home/friends/friends.component';
import { inject } from '@angular/core/primitives/di';
import { HomeService } from './services/home-service';
import { AppShellComponent } from './components/app-shell/app-shell.component';
import { ServerSettingsPageComponent } from './pages/server-settings-page/server-settings-page.component';
import { BANS_CATEGORY, MEMBERS_CATEGORY, ROLES_CATEGORY } from './pages/server-settings-page/server-settings.categories';
import { ServerRolesSettingsComponent } from './components/settings/server-roles-settings/server-roles-settings.component';
import { ServerMembersSettingsComponent } from './components/settings/server-members-settings/server-members-settings.component';
import { ServerBansSettingsComponent } from './components/settings/server-bans-settings/server-bans-settings.component';
import { serverExistsGuard } from './services/guards/serverExistsGuard';
import { roleGuard } from './services/guards/roleGuard';
import { inviteGuard } from './services/guards/inviteGuard';
import { AdminPanelPageComponent } from './pages/admin-panel-page/admin-panel-page.component';
import { USERS_CATEGORY } from './pages/admin-panel-page/admin-panel.categories';
import { AdminUsersComponent } from './components/admin/admin-users/admin-users.component';
import { AdminUserDetailsComponent } from './components/admin/admin-user-details/admin-user-details.component';
import { AdminUserFormComponent } from './components/admin/admin-user-form/admin-user-form.component';


export const routes: Routes = [

    { path: 'not-found', component: NotFoundPageComponent },
    { path: 'login', component: AuthPageComponent, data: { mode: 'login' } },
    { path: 'register', component: AuthPageComponent, data: { mode: 'register' } },
    { path: 'invite', canActivate: [authGuard, inviteGuard], children: [] },
    {path: 'servers/:serverId/settings', component: ServerSettingsPageComponent, canActivate: [authGuard, serverExistsGuard], children: [
        { path: '', redirectTo: ROLES_CATEGORY.route, pathMatch: 'full' },
        { path: ROLES_CATEGORY.route, component: ServerRolesSettingsComponent },
        { path: MEMBERS_CATEGORY.route, component: ServerMembersSettingsComponent },
        { path: BANS_CATEGORY.route, component: ServerBansSettingsComponent },
    ]},
    {path: 'admin', component: AdminPanelPageComponent, canActivate: [authGuard, roleGuard('admin')], children: [
        { path: '', redirectTo: USERS_CATEGORY.route, pathMatch: 'full' },
        { path: USERS_CATEGORY.route, component: AdminUsersComponent, children: [
            { path: 'new', component: AdminUserFormComponent },
            { path: ':userId', component: AdminUserDetailsComponent },
            { path: ':userId/edit', component: AdminUserFormComponent },
        ]},
    ]},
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
                path: 'servers/:serverId', component: ServerPage, canActivate: [authGuard, serverExistsGuard], children: [
                    { path: '', component: ServerIndexComponent, canActivate: [serverIndexGuard] },
                    { path: ':channelId', component: ServerChatComponent },
                ]
            },
        ]
    },
    { path: '**', component: NotFoundPageComponent}
];




