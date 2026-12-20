import { Component, inject } from '@angular/core';
import { ToastService } from '../../services/toast.service';

@Component({
  imports: [],
  selector: 'app-toast-container',
  styleUrl: './toast-container.component.scss',
  templateUrl: './toast-container.component.html',
})
export class ToastContainerComponent {
  protected toastService = inject(ToastService);
}
