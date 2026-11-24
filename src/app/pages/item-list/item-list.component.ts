import { Component } from '@angular/core';
import { ITEMS } from '../../models/items';
import { RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  selector: 'app-item-list',
  styleUrl: './item-list.component.scss',
  templateUrl: './item-list.component.html',
})
export class ItemListComponent {
  public items = ITEMS;
}
