import { Routes } from '@angular/router';
import { HomeComponent } from './pages/home/home.component';
import { ItemListComponent } from './pages/item-list/item-list.component';
import { ItemDetailComponent } from './pages/item-detail/item-detail.component';
import { NotFoundComponent } from './pages/not-found/not-found.component';

export const routes: Routes = [
    { path: '', component: HomeComponent, pathMatch: 'full' },
    { path: 'items', component: ItemListComponent },
    { path: 'items/:id', component: ItemDetailComponent },
    { path: '**', component: NotFoundComponent },
];
