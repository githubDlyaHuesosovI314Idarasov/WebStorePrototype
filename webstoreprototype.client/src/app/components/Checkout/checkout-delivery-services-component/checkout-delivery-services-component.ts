import { Component, Input } from '@angular/core';
import { DeliveryService } from '../../../interfaces/delivery-service';

@Component({
  selector: 'app-checkout-delivery-services-component',
  imports: [],
  templateUrl: './checkout-delivery-services-component.html',
  styleUrl: './checkout-delivery-services-component.css',
})
export class CheckoutDeliveryServicesComponent {
  @Input() deliverySerivces: DeliveryService[] = [];
}
