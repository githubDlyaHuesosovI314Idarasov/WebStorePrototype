import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import IntlTelInput from '@intl-tel-input/angular';
import Keycloak from 'keycloak-js';
import { ProfileChangePasswordComponent } from '../profile-change-password-component/profile-change-password-component';
import { ProfileChangeEmailComponent } from '../profile-change-email-component/profile-change-email-component';
import { ProfileChangePhoneNumberComponent } from '../profile-change-phone-number-component/profile-change-phone-number-component';
import { Observable } from 'rxjs';
import { UpdateProfileRequest } from '../../../interfaces/forms/update-profile-request';
import { ProfileService } from '../../../services/profile-service/profile-service';

@Component({
  selector: 'app-edit-profile-page-component',
  imports: [ReactiveFormsModule, IntlTelInput, ProfileChangePasswordComponent, ProfileChangeEmailComponent, ProfileChangePhoneNumberComponent],
  templateUrl: './edit-profile-page-component.html',
  styleUrl: './edit-profile-page-component.css',
})
export class EditProfilePageComponent implements OnInit {

  private fb = inject(FormBuilder);
  private keycloak = inject(Keycloak);
  private profileApi = inject(ProfileService);
  readonly loadUtils = () => import('intl-tel-input/utils');
  readonly phoneInputAttributes: Record<string, string> = {
    class: 'form-control',
    autocomplete: 'tel',
    'aria-label': 'Phone Number',
  };
  form = this.fb.group({
    username: [{ value: '', disabled: true }],
    email: [{ value: '', disabled: true }],
    firstName: [''],
    secondName: [''],
    thirdName: [''],
    phoneNumber: [{ value: '', disabled: true }]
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

  save() {
    const {firstName, secondName, thirdName} = this.form.getRawValue();
    const request: UpdateProfileRequest = {firstName, secondName, thirdName};

    this.profileApi.updateProfile(request);
  }
}
