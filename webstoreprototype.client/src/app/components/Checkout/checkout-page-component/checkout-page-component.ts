import { Component } from '@angular/core';
import { CheckoutFormComponent } from "../checkout-form-component/checkout-form-component";

@Component({
  selector: 'app-checkout-page-component',
  imports: [ CheckoutFormComponent],
  templateUrl: './checkout-page-component.html',
  styleUrl: './checkout-page-component.css',
})
export class CheckoutPageComponent {

}
