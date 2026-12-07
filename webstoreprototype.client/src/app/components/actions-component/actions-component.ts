import { Component, inject, effect, signal } from '@angular/core';
import { RouterLink } from "@angular/router";
import Keycloak from 'keycloak-js';
import { KEYCLOAK_EVENT_SIGNAL, KeycloakEventType, ReadyArgs, typeEventArgs } from 'keycloak-angular';
import {faBalanceScale, faHeart} from '@fortawesome/free-solid-svg-icons';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { FaIconComponent } from "@fortawesome/angular-fontawesome";
import { LoginLinkComponent } from "../login-link-component/login-link-component";
import { RegisterLinkComponent } from "../register-link-component/register-link-component";
import { ProfileLinkComponent } from "../Profile/profile-link-component/profile-link-component";
import { LogoutLinkComponent } from "../logout-link-component/logout-link-component";

@Component({
  selector: 'app-actions-component',
  imports: [RouterLink, FaIconComponent, FontAwesomeModule, LoginLinkComponent, RegisterLinkComponent, ProfileLinkComponent, LogoutLinkComponent],
  templateUrl: './actions-component.html',
  styleUrl: './actions-component.css',
})
export class ActionsComponent {
  private readonly keycloak = inject(Keycloak);
  private readonly keycloakEventSignal = inject(KEYCLOAK_EVENT_SIGNAL);
  authenticated = signal(false);

  faBalanceScale = faBalanceScale;
  faHeart = faHeart;

  
  constructor() {
    effect(() => {
        const event = this.keycloakEventSignal();

        console.log('Keycloak event:', event.type);
        console.log('Keycloak authenticated:', this.keycloak.authenticated);

        switch (event.type) {
          case KeycloakEventType.Ready:
          case KeycloakEventType.AuthSuccess:
          case KeycloakEventType.AuthRefreshSuccess:
          case KeycloakEventType.AuthLogout:
            this.authenticated.set(this.keycloak.authenticated === true);
            break;
        }
      });
  }


  login(){
    this.keycloak.login(); 
  }

  register(){
    this.keycloak.register();
  }

  logout(){
    this.keycloak.logout();
  }
}
