import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import Keycloak from 'keycloak-js';
import { ProfileChangePasswordComponent } from '../profile-change-password-component/profile-change-password-component';
import { ProfileChangeEmailComponent } from '../profile-change-email-component/profile-change-email-component';

@Component({
  selector: 'app-edit-profile-page-component',
  imports: [ReactiveFormsModule, ProfileChangePasswordComponent, ProfileChangeEmailComponent],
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
    const attributes = profile.attributes ?? {};
    const attr = (key: string): string => {
      const value = attributes[key];
      if(Array.isArray(value)) return String(value[0] ?? '');
      return typeof value === 'string' ? value : '';
    };


    this.form.patchValue({
      username:  profile.username ?? '',
      email: profile.email ?? '',
      firstName: profile.firstName ?? '',
      secondName: profile.lastName ?? '',
      thirdName: attr('thirdName'),
      phoneNumber: attr('phoneNumber'),
    })
  }

  save(){
    const data = this.form.getRawValue();
    console.log()
  }
}
