import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import Keycloak from 'keycloak-js';

@Component({
  selector: 'app-edit-profile-page-component',
  imports: [ReactiveFormsModule],
  templateUrl: './edit-profile-page-component.html',
  styleUrl: './edit-profile-page-component.css',
})
export class EditProfilePageComponent {
 
  private fb = inject(FormBuilder);
  private keycloak = inject(Keycloak);
  form = this.fb.group({
    username: [{value: '', disabled: true}],
    email: [''],
    firstName: [''],
    secondName: [''],
    thirdName: [''],
    phoneNumber: ['']
  });
  
  async ngOnInit(){
    if(!this.keycloak.authenticated) return;

    const profile = await this.keycloak.loadUserProfile();
    const claims = await this.keycloak.tokenParsed ?? {};

    this.form.patchValue({
      username:  profile.username ?? '',
      email: profile.email ?? '',
      firstName: profile.firstName ?? '',
      secondName: profile.lastName ?? '',
      thirdName: claims['thirdname']  ?? '',
      phoneNumber: claims['phoneNumber'] ?? '',
    })
  }

  
}
