import { Component, inject, input, output } from '@angular/core';
import { AddressService } from '../../../services/address-service/address-service';
import { AsyncPipe } from '@angular/common';
import { ReactiveFormsModule, FormsModule, FormControl  } from '@angular/forms';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { Observable, of } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap, filter, startWith } from 'rxjs/operators';
import { CityInfo } from '../../../interfaces/city-info';
import { AutocompleteQuery } from '../../../interfaces/queryParams/autocomplete-query';
import { toObservable } from '@angular/core/rxjs-interop';
@Component({
  selector: 'app-settlement-select-form-component',
  imports: [AsyncPipe, FormsModule, ReactiveFormsModule, MatAutocompleteModule, MatInputModule, MatFormFieldModule, MatSlideToggleModule],
  templateUrl: './settlement-select-form-component.html',
  styleUrl: './settlement-select-form-component.css',
})
export class SettlementSelectFormComponent {

  addressService = inject(AddressService);
  control = input.required<FormControl<CityInfo | string | null>>();
  filteredCities : Observable<CityInfo[]>;


  private readonly baseQuery : Omit<AutocompleteQuery, 'text'> = {
    limit: 5,
    lang: 'ua',
    type: 'city',
    filter: 'countrycode:ua'
  };

constructor() {
    this.filteredCities = toObservable(this.control).pipe(
      switchMap(control => control.valueChanges.pipe(
        startWith(control.value),
        filter((value): value is string => typeof value === 'string'),
        debounceTime(300),
        distinctUntilChanged(),
        switchMap(text =>
          text && text.length >= 2 ? this.addressService.getCities({ text }) : of([])
        )
      ))
    );
  }


  displayCity(city: CityInfo): string {
    return city?.name ?? '';
  }
}
