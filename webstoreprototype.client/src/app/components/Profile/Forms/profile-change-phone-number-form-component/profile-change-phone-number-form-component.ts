import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { ProfileService } from '../../../../services/profile-service/profile-service';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import IntlTelInput from '@intl-tel-input/angular';
import { HttpErrorResponse } from '@angular/common/http';
import { PhoneChangeRequest } from '../../../../interfaces/forms/phone-change-request';
import { finalize } from 'rxjs';
import Keycloak from 'keycloak-js';
import { ConfirmCodeForm } from '../confirm-code-form/confirm-code-form';
import {
  clearPendingConfirmation,
  readPendingConfirmation,
} from '../../../../services/profile-service/pending-confirmation';

type PhoneNumberControlName = | 'newPhoneNumber' ;
type MessageType = 'success' | 'warning' | 'danger';
type Step = 'request' | 'confirm';

interface ApiProblem {
  title?: string;
  code?: string;
  extensions?: {
    code?: string;
  };
}

@Component({
  imports: [IntlTelInput, ReactiveFormsModule, ConfirmCodeForm],
  selector: 'app-profile-change-phone-number-form-component',
  styleUrl: './profile-change-phone-number-form-component.css',
  templateUrl: './profile-change-phone-number-form-component.html',
})
export class ProfileChangePhoneNumberFormComponent implements OnInit {

  private readonly fb = inject(FormBuilder);
  private readonly profileApi = inject(ProfileService);
  private readonly keycloak = inject(Keycloak);
  readonly loadUtils = () => import('intl-tel-input/utils');
  readonly phoneInputAttributes: Record<string, string> = {
    class: 'form-control',
    autocomplete: 'tel',
    'aria-label': 'New phone number',
  };
  e164Pattern: RegExp = /^\+[1-9]\d{6,14}$/
  formMessage = '';
  messageType: MessageType = 'warning';
  isSubmitting = false;
  step: Step = 'request';
  pendingTarget = '';
  pendingCode = '';

  private serverErrors: Partial<Record<PhoneNumberControlName, string>> = {};
  readonly form = this.fb.nonNullable.group({
    newPhoneNumber: ['', [Validators.required, Validators.pattern(this.e164Pattern)]]
  });

  constructor() {
    this.form.controls.newPhoneNumber.valueChanges
    .pipe(takeUntilDestroyed())
    .subscribe(() => this.clearServerError('newPhoneNumber'));
  }

  ngOnInit(): void {
    const pending = readPendingConfirmation('phone');
    if (pending) {
      this.pendingTarget = pending.target;
      this.pendingCode = pending.code;
      this.step = 'confirm';
    }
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

    const {newPhoneNumber} = this.form.getRawValue();
    const request: PhoneChangeRequest = { newPhoneNumber };
    this.isSubmitting = true;

    this.profileApi.requestPhoneChange(request)
    .pipe(finalize(() => { this.isSubmitting = false }))
    .subscribe({
      next: () => {
        this.form.reset();
        this.serverErrors = {};
        this.formMessage = '';
        this.pendingTarget = newPhoneNumber;
        this.pendingCode = '';
        this.step = 'confirm';
      },
      error: (error: HttpErrorResponse) => {
        this.messageType = 'danger';
        this.formMessage = `${this.getErrorMessage(error)}`;
      }
    });
  }

  onConfirmed(): void {
    clearPendingConfirmation();
    this.step = 'request';
    this.pendingTarget = '';
    this.pendingCode = '';
    this.messageType = 'success';
    this.formMessage = 'Phone number changed successfully.';
  }

  onCancelConfirm(): void {
    clearPendingConfirmation();
    this.step = 'request';
    this.pendingTarget = '';
    this.pendingCode = '';
    this.formMessage = '';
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
        case 'newPhoneNumber':
          return 'New phone number is required';
      }
    }

    if(control.hasError('pattern')){
      return 'Enter the phone number in international format, for example +380501234567.';
    }

    if(control.hasError('invalidPhone')){
      return 'Enter a valid phone number for the selected country.';
    }

    return '';
  }

  private getErrorCode(error: HttpErrorResponse): string | undefined {
    const problem = error.error as ApiProblem | null | undefined;
    return problem?.title ?? problem?.code ?? problem?.extensions?.code;
  }

  private startReauth(): void {
    void this.keycloak.login({ prompt: 'login' }).catch(() => {
      this.messageType = 'danger';
      this.formMessage = 'Could not start sign-in. Please try again.';
    });
  }

  private getErrorMessage(error: HttpErrorResponse) : string{
    const code = this.getErrorCode(error);

    switch(code){
      case 'REAUTH_REQUIRED':
        this.startReauth();
        return 'For your security, sign in again to continue.';
      case 'TOO_MANY_REQUESTS':
        return 'Please wait before requesting a new code.';
      case 'DAILY_LIMIT_EXCEEDED':
        return 'Daily limit reached. Try again tomorrow.';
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
        if(error.status === 403) {
          return 'This action requires a fresh sign-in. Please sign in again.';
        }
        if(error.status === 429) {
          return 'Too many requests. Please try again later.';
        }
        if(error.status >= 500){
          return 'A server error occurred. Please try again later.';
        }
        return 'Phone number change has failed. Please try again';
    }
  }

  private clearServerError(controlName: PhoneNumberControlName) : void{
    delete this.serverErrors[controlName];
    this.formMessage = '';
  }
}
