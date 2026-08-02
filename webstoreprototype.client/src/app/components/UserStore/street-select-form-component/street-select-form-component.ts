import { Component, effect, inject, input } from '@angular/core';
import { AddressService } from '../../../services/address-service/address-service';
import { AsyncPipe } from '@angular/common';
import { ReactiveFormsModule, FormsModule, FormControl  } from '@angular/forms';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { Observable, of } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap, filter, startWith } from 'rxjs/operators';
import { AutocompleteQuery } from '../../../interfaces/queryParams/autocomplete-query';
import { StreetInfo } from '../../../interfaces/street-info';
import { CityInfo } from '../../../interfaces/city-info';
import { toObservable } from '@angular/core/rxjs-interop';

@Component({
  selector: 'app-street-select-form-component',
  imports: [AsyncPipe, FormsModule, ReactiveFormsModule, MatAutocompleteModule, MatInputModule, MatFormFieldModule, MatSlideToggleModule],
  templateUrl: './street-select-form-component.html',
  styleUrl: './street-select-form-component.css',
})
export class StreetSelectFormComponent {
  addressService = inject(AddressService);
  control = input.required<FormControl<StreetInfo | string | null>>();
  filteredStreets : Observable<StreetInfo[]>;
  selectedCity = input<CityInfo | null>(null);

  private readonly baseQuery : Omit<AutocompleteQuery, 'text' | 'filter'> = {
    limit: 5,
    lang: 'ua',
    type: 'street',
  };

  constructor() {
    effect(() => {
      const city = this.selectedCity();
      const ctrl = this.control();
      if (city) {
        ctrl.enable();
      } else {
        ctrl.disable();
        ctrl.setValue(null);
      }
    });

    this.filteredStreets = toObservable(this.control).pipe(
      switchMap(control => control.valueChanges.pipe(
        startWith(control.value),
        filter((value): value is string => typeof value === 'string'),
        debounceTime(300),
        distinctUntilChanged(),
        switchMap(text => {
          const city = this.selectedCity();
          if (!city || !text || text.length < 2) return of([]);

          const query: AutocompleteQuery = {
            text,
            ...this.baseQuery,
            filter: `placeId:${city.placeId}`,
          };

          return this.addressService.getStreets(query);
        })
      ))
    );
  }


  displayStreet(value: StreetInfo | string | null): string {
      if (!value) return '';
      return typeof value === 'string' ? value : value.name;
    }
  }
