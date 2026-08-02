import { Component } from '@angular/core';
import IntlTelInput from "@intl-tel-input/angular";
import "intl-tel-input/styles"; 

@Component({
  selector: 'app-checkout-recipient-info-component',
  imports: [IntlTelInput],
  templateUrl: './checkout-recipient-info-component.html',
  styleUrl: './checkout-recipient-info-component.css',
})
export class CheckoutRecipientInfoComponent 
{
  loadUtils = () => import("intl-tel-input/utils");
}
