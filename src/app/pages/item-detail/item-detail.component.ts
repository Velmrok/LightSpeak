import { Component } from '@angular/core';
import { Item, ITEMS } from '../../models/items';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  selector: 'app-item-detail',
  styleUrl: './item-detail.component.scss',
  templateUrl: './item-detail.component.html',
})
export class ItemDetailComponent {
  item: Item | undefined;

  constructor(route: ActivatedRoute) {
    const id = Number(route.snapshot.paramMap.get('id'));
    this.item = ITEMS.find((i) => i.id === id);
  }
}
