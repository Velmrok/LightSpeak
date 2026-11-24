import { Component, inject, OnInit } from '@angular/core';
import { Item, ITEMS } from '../../models/items';
import { ActivatedRoute} from '@angular/router';

@Component({
  imports: [],
  selector: 'app-item-detail',
  styleUrl: './item-detail.component.scss',
  templateUrl: './item-detail.component.html',
})
export class ItemDetailComponent implements OnInit  {
  private route = inject(ActivatedRoute);
  public item: Item | undefined;

  public ngOnInit() :void{
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.item = ITEMS.find((i) => i.id === id);
  }

}
