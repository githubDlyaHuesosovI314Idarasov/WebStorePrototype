import { Component, effect, input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatFormField, MatLabel, MatError } from "@angular/material/input";
import { StreetInfo } from '../../../interfaces/street-info';

@Component({
  selector: 'app-house-number-select-form-component',
  imports: [MatFormField, MatLabel, MatError, ReactiveFormsModule],
  templateUrl: './house-number-select-form-component.html',
  styleUrl: './house-number-select-form-component.css',
})
export class HouseNumberSelectFormComponent {
  control = input.required<FormControl<string | null>>();
  selectedStreet = input<StreetInfo | string | null>(null);

  constructor() {
    effect(() => {
      const street = this.selectedStreet();
      const ctrl = this.control();
      const streetSelected = street && typeof street === 'object';

      if (streetSelected) {
        ctrl.enable();
      } else {
        ctrl.disable();
        ctrl.setValue(null);
      }
    });
  }
}
