import { Component } from '@angular/core';
import { CheckoutRecipientInfoComponent } from "../checkout-recipient-info-component/checkout-recipient-info-component";
import { CheckoutDeliveryServicesComponent } from "../checkout-delivery-services-component/checkout-delivery-services-component";
import { CheckoutPaymentServicesComponent } from "../checkout-payment-services-component/checkout-payment-services-component";

@Component({
  selector: 'app-checkout-form-component',
  imports: [CheckoutRecipientInfoComponent, CheckoutDeliveryServicesComponent, CheckoutPaymentServicesComponent],
  templateUrl: './checkout-form-component.html',
  styleUrl: './checkout-form-component.css',
})
export class CheckoutFormComponent {

}
