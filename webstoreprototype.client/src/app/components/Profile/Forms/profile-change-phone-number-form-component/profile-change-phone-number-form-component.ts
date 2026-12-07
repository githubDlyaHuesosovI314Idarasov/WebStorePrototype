import { Component, inject } from '@angular/core';
import { AbstractControl, FormBuilder, Validators, ValidationErrors, ReactiveFormsModule } from '@angular/forms';
import { ProfileService } from '../../../../services/profile-service/profile-service';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import IntlTelInput from "@intl-tel-input/angular";
import "intl-tel-input/styles";
import { HttpErrorResponse } from '@angular/common/http';
import { ChangePhoneNumberRequest } from '../../../../interfaces/forms/change-phone-number-request';
import { finalize } from 'rxjs';
import { error } from 'console';

type PhoneNumberControlName = | 'currentPhoneNumber' | 'newPhoneNumber' ;
type MessageType = 'success' | 'warning' | 'danger';

@Component({
  imports: [IntlTelInput, ReactiveFormsModule],
  selector: 'app-profile-change-phone-number-form-component',
  styleUrl: './profile-change-phone-number-form-component.css',
  templateUrl: './profile-change-phone-number-form-component.html',
})
export class ProfileChangePhoneNumberFormComponent {

  private readonly fb = inject(FormBuilder);
  private readonly profileApi = inject(ProfileService);
  loadUtils = () => import("intl-tel-input/utils");
  e164Pattern: RegExp = /^\+[1-9]\d{6,14}$/
  formMessage = '';
  messageType: MessageType = 'warning';
  isSubmitting = false;

  private serverErrors: Partial<Record<PhoneNumberControlName, string>> = {};
  readonly form = this.fb.nonNullable.group({

    currentPhoneNumber: ['', [Validators.required]],
    newPhoneNumber: ['', [Validators.required]] 

  },{
    validators: this.phoneNumberMatchValidator
  });


  constructor() {
    this.form.controls.currentPhoneNumber.valueChanges
    .pipe(takeUntilDestroyed())
    .subscribe(() => this.clearServerError('currentPhoneNumber'));

    this.form.controls.newPhoneNumber.valueChanges
    .pipe(takeUntilDestroyed())
    .subscribe(() => this.clearServerError('newPhoneNumber'));
  }


  changePhoneNumber() : void {
    if(this.isSubmitting){
      return;
    }

    this.formMessage = '';
    this.serverErrors = {};

    if(this.form.invalid){
      this.form.markAllAsTouched();
      this.messageType = 'warning';
      this.formMessage = 'Please correct the highlight fields.';
      return;
    }

    const {currentPhoneNumber, newPhoneNumber} = this.form.getRawValue();
    const request: ChangePhoneNumberRequest = {currentPhoneNumber, newPhoneNumber};
    this.isSubmitting = true;

    this.profileApi.changePhoneNumber(request)
    .pipe(finalize(() => { this.isSubmitting = false }))
    .subscribe({
      next: () => {},
      error: (error: HttpErrorResponse) => {
        this.formMessage = `${this.getErrorMessage(error)}`;
      }
    });
  }

  getFieldError(controlName: PhoneNumberControlName) : string{
    const control = this.form.controls[controlName];
    const serverError = this.serverErrors[controlName];

    if(serverError){
      return serverError;
    }

    if(!control.touched && !control.dirty){
      return '';
    }

    if(control.hasError('required')){
      switch(controlName)
      {
        case 'currentPhoneNumber':
          return 'Current phone number is required';
        case 'newPhoneNumber':
          return 'New phone number is required';
      }
    }
    return '';
  }

  private getErrorMessage(error: HttpErrorResponse) : string{
    const code = error.error?.code ?? error.error?.extensions.code;

    switch(code){
      case 'TOO_MANY_ATTEMPTS':
        return "Too many attemps. Try again later.";
      case 'USER_UNAVAILABLE':
        return "User not found or not available.";
      case 'CURRENT_PHONE_MISMATCH': 
        return "Current phone number does not match.";
      case 'INVALID_PHONE_NUMBER': 
        return "Invalid phone number.";
      case 'SAME_PHONE_NUMBER': 
        return "New phone number must differ from the current one.";
      case 'PHONE_NUMBER_IN_USE':
        return "Phone number is already in use.";
      default:
        if(error.status === 0){
          return 'Unable to connect to the server. Check your network connection.';
        }
        if(error.status === 401) {
          return 'Your session has expired. Please sign in again.';
        }
        if(error.status >= 500){
          return 'A server error occurred. Please try again later.';
        }
        return 'Phone number change has failed. Please try again';
    }

  }

  private phoneNumberMatchValidator(control: AbstractControl) : ValidationErrors | null{
    const currentPhoneNumber = control.get('currentPhoneNumber')?.value;
    const newPhoneNumber = control.get('newPhoneNumber')?.value;
  
    if(!currentPhoneNumber || !newPhoneNumber) {
      return null;
    }

    return currentPhoneNumber != newPhoneNumber ? { phoneNumberMismatch: true } : null;
  }

  private clearServerError(controlName: PhoneNumberControlName) : void{
    delete this.serverErrors[controlName];
    this.formMessage = '';
  }
}
