import { Component, inject } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { ProfileService } from '../../../../services/profile-service/profile-service';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeEmailRequest } from '../../../../interfaces/forms/change-email-request';
import { ChangePasswordRequest } from '../../../../interfaces/forms/change-password-request';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize } from 'rxjs';

type PasswordControlName = 
  | 'currentPassword'
  | 'newPassword'
  | 'confirmNewPassword';

type MessageType = 'success' | 'danger' | 'warning';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-profile-change-password-form-component',
  styleUrl: './profile-change-password-form-component.css',
  templateUrl: './profile-change-password-form-component.html',
})
export class ProfileChangePasswordFormComponent {

  private readonly fb = inject(FormBuilder);
  private readonly profileApi = inject(ProfileService);
  formMessage = ''; 
  messageType: MessageType = 'warning';
  isSubmitting = false;

  private serverErrors: Partial<Record<PasswordControlName, string>> = {};

  readonly form = this.fb.nonNullable.group({
    currentPassword: ['', [Validators.required]],
    newPassword: ['', [Validators.required, Validators.minLength(8)]],
    confirmNewPassword: ['', [Validators.required]]
  }, 
  {
    validators: this.passwordMatchValidator
  });  
  constructor(){
    this.form.controls.currentPassword.valueChanges
    .pipe(takeUntilDestroyed())
    .subscribe(() => this.clearServerError('currentPassword'));

    this.form.controls.newPassword.valueChanges
    .pipe(takeUntilDestroyed())
    .subscribe(() => this.clearServerError('newPassword'));

    this.form.controls.confirmNewPassword.valueChanges
    .pipe(takeUntilDestroyed())
    .subscribe(() => this.clearServerError('confirmNewPassword'));
  }
  
  private passwordMatchValidator(control: AbstractControl) : ValidationErrors | null{
    const newPassword = control.get('newPassword')?.value;
    const confirmNewPassword = control.get('confirmNewPassword')?.value;
  
    if(!newPassword || !confirmNewPassword) {
      return null;
    }

    return newPassword === confirmNewPassword ? null : { passwordMismatch: true }
  }

  getFieldError(controlName: PasswordControlName): string {
    const control = this.form.controls[controlName];
    const serverError = this.serverErrors[controlName];

    if(serverError){
      return serverError;
    }

    if(!control.touched && !control.dirty){
      return '';
    }

    if(control.hasError('required')){
      switch(controlName){
        case 'currentPassword':
          return 'Current password is required';
        case 'newPassword':
          return 'New Password is required';
        case 'confirmNewPassword':
          return 'Please confirm your password';
      }
    }

    if(controlName === 'newPassword' && control.hasError('minlenght')){
      return 'Password must contain at least 8 characters';
    }

    if(controlName === 'confirmNewPassword' && this.form.hasError('passwordMissmatch')){
      return 'Passwords do not match';
    }
    return '';
  }

  private clearServerError(controlName: PasswordControlName): void{
    delete this.serverErrors[controlName];
    this.formMessage = '';
  }

  private getErrorMessage(error: HttpErrorResponse): string {
    const code = error.error?.code ?? error.error?.extensions?.code;

    switch(code)
    {
      case 'INVALID_CURRENT_PASSWORD':
        this.serverErrors.currentPassword = 'The current password is incorrect.';
        this.form.controls.currentPassword.markAsTouched();
        return 'Password was not changed. Check your current password.';
      case 'INVALID_REQUEST': 
        return 'The password change request is invalid. Check the entered data.';
      case 'USER_NOT_FOUND':
        return 'The user account could not be found.';
      case 'USER_UNAVAILABLE':
        return 'The user account is currently unavailable.';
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
        return 'Password change has failed. Please try again';
    }
  }

  changePassword() : void {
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
    const {currentPassword, newPassword} = this.form.getRawValue();
    const request: ChangePasswordRequest = {currentPassword, newPassword}
    this.isSubmitting = true;

    this.profileApi.changePassword(request)
      .pipe(
        finalize(() => {
          this.isSubmitting = false;
        })
      )
      .subscribe({
        next: () => {
          this.form.reset();
          this.formMessage = 'Password changed successfully';
        }, 
        error: (error: HttpErrorResponse) => {
          this.formMessage =  `${this.getErrorMessage(error)}`;
        }
      })
  }
  
}
