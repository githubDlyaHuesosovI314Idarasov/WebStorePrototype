import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CityInfo } from '../../interfaces/city-info';
import { StreetInfo } from '../../interfaces/street-info';
import { AutocompleteQuery } from '../../interfaces/queryParams/autocomplete-query';
import { ChangePasswordRequest } from '../../interfaces/forms/change-password-request';
import { ChangeEmailRequest } from '../../interfaces/forms/change-email-request';
import Keycloak from 'keycloak-js';
import { ChangePhoneNumberRequest } from '../../interfaces/forms/change-phone-number-request';

@Injectable({
  providedIn: 'root',
})
export class ProfileService {

  private readonly baseUrl = 'http://localhost:5000/api/profile';
  private readonly http = inject(HttpClient);
  private readonly keycloak = inject(Keycloak);


  changePassword(request: ChangePasswordRequest) : Observable<void>{
      const token = this.keycloak
    return this.http.put<void>(`${this.baseUrl}/password-reset`, request);
  }

  changeEmail(request: ChangeEmailRequest) : Observable<void>{
    return this.http.put<void>(`${this.baseUrl}/change-email`, request)
  }

  changePhoneNumber(request: ChangePhoneNumberRequest) : Observable<void>{
    return this.http.put<void>(`${this.baseUrl}/change-phone-number`, request);
  }

}
