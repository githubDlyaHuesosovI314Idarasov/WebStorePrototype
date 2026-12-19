import { HttpClient } from '@angular/common/http';
import { Component, signal, inject} from '@angular/core';
import { CommonModule } from '@angular/common';
import { WeatherForecast } from './weather-forecast';
import { FooterComponent } from './components/footer-component/footer-component';
import { RouterOutlet, RouterModule } from '@angular/router';
import { NavbarComponent } from './components/navbar-component/navbar-component';



@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  imports: [CommonModule, RouterModule, FooterComponent, RouterOutlet, NavbarComponent], //FontAwesomeModule],
  standalone: true,
  styleUrl: './app.css',
})
export class App  {

  protected readonly title = signal('webstoreapp.client');
}
