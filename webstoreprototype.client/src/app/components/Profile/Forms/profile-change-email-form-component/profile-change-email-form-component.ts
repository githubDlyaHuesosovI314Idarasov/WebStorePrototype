import { Component, inject, OnInit } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { ProfileService } from '../../../../services/profile-service/profile-service';
import { HttpErrorResponse } from '@angular/common/http';
import { EmailChangeRequest } from '../../../../interfaces/forms/email-change-request';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize } from 'rxjs';
import Keycloak from 'keycloak-js';
import { ConfirmCodeForm } from '../confirm-code-form/confirm-code-form';
import {
  clearPendingConfirmation,
  readPendingConfirmation,
} from '../../../../services/profile-service/pending-confirmation';

type EmailControlName =
  | 'newEmail'
  | 'confirmNewEmail';

type MessageType = 'success' | 'danger' | 'warning';
type Step = 'request' | 'confirm';

interface ApiProblem {
  title?: string;
  code?: string;
  extensions?: {
    code?: string;
  };
}

@Component({
  imports: [ReactiveFormsModule, ConfirmCodeForm],
  selector: 'app-profile-change-email-form-component',
  styleUrl: './profile-change-email-form-component.css',
  templateUrl: './profile-change-email-form-component.html',
})

export class ProfileChangeEmailFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly profileApi = inject(ProfileService);
  private readonly keycloak = inject(Keycloak);

  formMessage = '';
  messageType: MessageType = 'warning';
  isSubmitting = false;
  step: Step = 'request';
  pendingTarget = '';
  pendingCode = '';
  private serverErrors: Partial<Record<EmailControlName, string>> = {};

  readonly form = this.fb.nonNullable.group({
    newEmail: ['', [Validators.required, Validators.email]],
    confirmNewEmail: ['', [Validators.required, Validators.email]]
  },
  {
    validators: this.emailMatchValidator
  });

  constructor() {
    this.form.controls.newEmail.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.clearServerError('newEmail'));

      this.form.controls.confirmNewEmail.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.clearServerError('confirmNewEmail'));
  }

  ngOnInit(): void {
    const pending = readPendingConfirmation('email');
    if (pending) {
      this.pendingTarget = pending.target;
      this.pendingCode = pending.code;
      this.step = 'confirm';
    }
  }

  getFieldError(controlName: EmailControlName){
    const control = this.form.controls[controlName];
    const serverError = this.serverErrors[controlName];

    if(serverError){
      return serverError;
    }

    if(!control.touched && !control.dirty){
      return '';
    }

    if(control.hasError('required')) {
      switch(controlName){
        case 'newEmail':
          return 'New Email is required.';
        case 'confirmNewEmail':
          return 'Please confirm your email.';
      }
    }

    if(control.hasError('email')){
      return 'Please enter a vaild email address';
    }

    if(controlName === 'confirmNewEmail' && this.form.hasError('emailMismatch')){
      return 'Email adress do not match';
    }
    return '';
  }


  changeEmail() : void {
    if(this.isSubmitting){
      return;
    }

    this.formMessage = '';
    this.serverErrors = {};

    if(this.form.invalid){
      this.form.markAllAsTouched();
      this.messageType = 'warning';
      this.formMessage = 'Please correct the highlighted fields.';

      return;
    }

    const { newEmail } = this.form.getRawValue();
    const request: EmailChangeRequest = { newEmail };
    this.isSubmitting = true;

    this.profileApi.requestEmailChange(request)
      .pipe(
        finalize(() => {
            this.isSubmitting = false;
        })
      )
      .subscribe({
        next: () => {
          this.form.reset();
          this.serverErrors = {};
          this.formMessage = '';
          this.pendingTarget = newEmail;
          this.pendingCode = '';
          this.step = 'confirm';
        },
        error: (error: HttpErrorResponse) => {
          this.messageType = 'danger';
          this.formMessage = this.getErrorMessage(error)
        }
      })
  }

  onConfirmed(): void {
    clearPendingConfirmation();
    this.step = 'request';
    this.pendingTarget = '';
    this.pendingCode = '';
    this.messageType = 'success';
    this.formMessage = 'Email changed successfully.';
  }

  onCancelConfirm(): void {
    clearPendingConfirmation();
    this.step = 'request';
    this.pendingTarget = '';
    this.pendingCode = '';
    this.formMessage = '';
  }

  private clearServerError(controlName: EmailControlName){
    delete this.serverErrors[controlName];
    this.formMessage = '';
  }

  private emailMatchValidator(control: AbstractControl) : ValidationErrors | null{
    const newEmail = control.get('newEmail')?.value;
    const confirmNewEmail = control.get('confirmNewEmail')?.value;

    if(!newEmail || !confirmNewEmail) {
      return null;
    }

    return newEmail === confirmNewEmail ? null : { emailMismatch: true }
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

  private getErrorMessage(error: HttpErrorResponse): string {
    const code = this.getErrorCode(error);

    switch(code)
    {
      case 'REAUTH_REQUIRED':
        this.startReauth();
        return 'For your security, sign in again to continue.';
      case 'EMAIL_ALREADY_EXISTS':
        this.serverErrors.newEmail = 'This email address is already in use';
        this.form.controls.newEmail.markAllAsTouched();
        return 'Email is already in use';
      case 'INVALID_EMAIL':
        return 'The email change request is invalid. Check the entered data.'
      case 'TOO_MANY_REQUESTS':
        return 'Please wait before requesting a new code.';
      case 'DAILY_LIMIT_EXCEEDED':
        return 'Daily limit reached. Try again tomorrow.';
      case 'USER_NOT_FOUND':
        return 'The user account could not be found';
      case 'USER_UNAVAILABLE':
        return 'The user account is currently unavailable';
      default:
        if(error.status === 0){
          return 'Unable to connect to the server. Check your network connection.';
        }
        if(error.status === 401){
          return 'Your session is expired. Please sign in again.';
        }
        if(error.status === 403){
          return 'This action requires a fresh sign-in. Please sign in again.';
        }
        if(error.status === 429){
          return 'Too many requests. Please try again later.';
        }
        if(error.status >= 500){
          return 'A server error occured. Please try again later.';
        }
        return 'Email change failed. Please try again.';
    }
  }
}
