import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CityInfo } from '../../interfaces/city-info';
import { StreetInfo } from '../../interfaces/street-info';
import { AutocompleteQuery } from '../../interfaces/queryParams/autocomplete-query';


@Injectable({
  providedIn: 'root',
})
export class AddressService {

  private readonly baseUrl = 'https://localhost:5000/api/geocoding';

  constructor(private http: HttpClient) {}

  getStreets(query: AutocompleteQuery): Observable<StreetInfo[]>{

    let params = new HttpParams({fromObject: query as any});
    return this.http.get<StreetInfo[]>(`${this.baseUrl}/autocomplete/streets`, {params});
  }

  getCities(query: AutocompleteQuery) : Observable<CityInfo[]>{

    let params = new HttpParams({fromObject: query as any});
    return this.http.get<CityInfo[]>(`${this.baseUrl}/autocomplete/cities`, {params});
  }

}
