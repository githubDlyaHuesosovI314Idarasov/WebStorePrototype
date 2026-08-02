import { Component, Input } from '@angular/core';
import { SettlementSelectFormComponent } from "../settlement-select-form-component/settlement-select-form-component";
import { StreetSelectFormComponent } from "../street-select-form-component/street-select-form-component";
import { CityInfo } from '../../../interfaces/city-info';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { StreetInfo } from '../../../interfaces/street-info';
import { HouseNumberSelectFormComponent } from "../house-number-select-form-component/house-number-select-form-component";
import { AddressInfo } from '../../../interfaces/address-info';

@Component({
  selector: 'app-user-store-profile-address-form',
  imports: [SettlementSelectFormComponent, StreetSelectFormComponent, HouseNumberSelectFormComponent],
  templateUrl: './user-store-profile-address-form.html',
  styleUrl: './user-store-profile-address-form.css',
})
export class UserStoreProfileAddressForm {
 
  // @Input() addressInfo !: AddressInfo;
  addressForm = new FormGroup({
    city: new FormControl<CityInfo | string | null>(null),
    street: new FormControl<StreetInfo | string | null>({ value: null, disabled: true }),
    houseNumber: new FormControl<string | null>(
    { value: null, disabled: true },
    { validators: [Validators.required, Validators.pattern(/^\d+[А-ЯҐЄІЇа-яґєії]?(\/\d+)?(-\d+)?$/)] })
  });

  getSelectedCity(): CityInfo | null {
    const value = this.addressForm.controls.city.value;
    return value && typeof value === 'object' ? value : null;
  }
}
