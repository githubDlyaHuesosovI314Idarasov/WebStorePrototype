import { Component, inject } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { ProfileService } from '../../../../services/profile-service/profile-service';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeEmailRequest } from '../../../../interfaces/forms/change-email-request';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize } from 'rxjs';

type EmailControlName = 
  | 'currentEmail'
  | 'newEmail'
  | 'confirmNewEmail';

type MessageType = 'success' | 'danger' | 'warning';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-profile-change-email-form-component',
  styleUrl: './profile-change-email-form-component.css',
  templateUrl: './profile-change-email-form-component.html',
})

export class ProfileChangeEmailFormComponent {
  private readonly fb = inject(FormBuilder);
  private readonly profileApi = inject(ProfileService);

  formMessage = '';
  messageType: MessageType = 'warning';
  isSubmitting = false;
  private serverErrors: Partial<Record<EmailControlName, string>> = {};

  readonly form = this.fb.nonNullable.group({
    currentEmail: ['', [Validators.required, Validators.email]],
    newEmail: ['', [Validators.required, Validators.email]],
    confirmNewEmail: ['', [Validators.required, Validators.email]]
  },
  {
    validators: this.emailMatchValidator  
  });
  constructor() {
    this.form.controls.currentEmail.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.clearServerError('currentEmail'));
    
    this.form.controls.newEmail.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.clearServerError('newEmail'));

      this.form.controls.confirmNewEmail.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.clearServerError('confirmNewEmail'));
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
        case 'currentEmail':
          return 'Current Email is required.';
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

    if(this.form.invalid){
      this.form.markAllAsTouched();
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

    const { currentEmail, newEmail } = this.form.getRawValue();
    const request: ChangeEmailRequest = {currentEmail, newEmail};
    this.isSubmitting = true;

    this.profileApi.changeEmail(request)
      .pipe(
        finalize(() => {
            this.isSubmitting = false;
        })
      )
      .subscribe({
        next: () => {
          this.form.reset();
          this.serverErrors = {};

          this.messageType = 'success';
          this.formMessage = 'Email changed successfully';
        },
        error: (error: HttpErrorResponse) => {
          this.messageType = 'danger';
          this.formMessage = this.getErrorMessage(error)
        }
      })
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

  private getErrorMessage(error: HttpErrorResponse): string {
    const code = error.error?.code ?? error.error?.extensions?.code;

    switch(code)
    {
      case 'INVALID_CURRENT_EMAIL':
        this.serverErrors.currentEmail = 'Currrent email address is incorrect';
        this.form.controls.currentEmail.markAllAsTouched();
        return 'Invalid current email';
      case 'EMAIL_ALREADY_EXISTS':
        this.serverErrors.newEmail = 'This email address is already in use'; 
        this.form.controls.newEmail.markAllAsTouched();
        return 'Email is already in use';
      case 'INVALID_REQUEST':
        return 'The email change request is invalid. Check the valid data.'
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
        if(error.status >= 500){
          return 'A server error occured. Please try again later.';
        }
        return 'Email change failed. Please try again.';
    }
  }
}
