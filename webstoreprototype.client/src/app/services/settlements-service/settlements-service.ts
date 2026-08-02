import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { FullAddress } from '../../interfaces/address-ifn';


@Injectable({
  providedIn: 'root',
})
export class SettlementsService {
  
  private readonly baseUrl = 'https://localhost:5000/api/geocoding';
  
  constructor(private http: HttpClient) {}

  getCities() : Observable<FullAddress[]>{
    return this.http.get<FullAddress[]>(`${this.baseUrl}/autocomplete/settlements`);
  }

  getStreets() : Observable<FullAddress[]>{
    return this.http.get<FullAddress[]>(`${this.baseUrl}/autocomplete/streets`);
  }
}
