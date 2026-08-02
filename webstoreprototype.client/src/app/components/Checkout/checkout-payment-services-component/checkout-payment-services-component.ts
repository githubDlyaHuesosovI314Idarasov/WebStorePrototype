import { Component, Input } from '@angular/core';
import { PaymentService } from '../../../interfaces/payment-service';

@Component({
  selector: 'app-checkout-payment-services-component',
  imports: [],
  templateUrl: './checkout-payment-services-component.html',
  styleUrl: './checkout-payment-services-component.css',
})
export class CheckoutPaymentServicesComponent {
  @Input() paymentServices: PaymentService[] = [];
}
