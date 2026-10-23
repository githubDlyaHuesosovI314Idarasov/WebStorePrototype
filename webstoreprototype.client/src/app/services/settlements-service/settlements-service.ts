import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CityInfo } from '../../interfaces/city-info';
import { StreetInfo } from '../../interfaces/street-info';



@Injectable({
  providedIn: 'root',
})
export class SettlementsService {
  
  private readonly baseUrl = 'https://localhost:5000/api/geocoding';
  
  constructor(private http: HttpClient) {}

  getCities() : Observable<CityInfo[]>{
    return this.http.get<CityInfo[]>(`${this.baseUrl}/autocomplete/cities`);
  }

  getStreets() : Observable<StreetInfo[]>{
    return this.http.get<StreetInfo[]>(`${this.baseUrl}/autocomplete/streets`);
  }
}
