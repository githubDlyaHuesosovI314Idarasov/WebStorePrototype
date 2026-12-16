import { HttpErrorResponse } from '@angular/common/http';
import {
  Component,
  DestroyRef,
  EventEmitter,
  Input,
  OnChanges,
  OnDestroy,
  Output,
  SimpleChanges,
  inject,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import Keycloak from 'keycloak-js';
import { finalize } from 'rxjs';
import { ConfirmCode } from '../../../../interfaces/forms/confirm-code';
import { VerificationChannel } from '../../../../interfaces/forms/verification-channel';
import { savePendingConfirmation } from '../../../../services/profile-service/pending-confirmation';
import { ProfileService } from '../../../../services/profile-service/profile-service';

type CodeControlName = 'code';
type MessageType = 'success' | 'danger' | 'warning';

interface ApiProblem {
  title?: string;
  code?: string;
  extensions?: {
    code?: string;
  };
}

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-confirm-code-form',
  styleUrl: './confirm-code-form.css',
  templateUrl: './confirm-code-form.html',
})
export class ConfirmCodeForm implements OnChanges, OnDestroy {
  private readonly fb = inject(FormBuilder);
  private readonly profileApi = inject(ProfileService);
  private readonly keycloak = inject(Keycloak);
  private readonly destroyRef = inject(DestroyRef);

  @Input({ required: true }) purpose: VerificationChannel = 'email';
  @Input() target = '';
  @Input() initialCode = '';

  @Output() confirmed = new EventEmitter<void>();
  @Output() cancelled = new EventEmitter<void>();

  readonly form = this.fb.nonNullable.group({
    code: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]],
  });

  formMessage = '';
  messageType: MessageType = 'warning';
  isSubmitting = false;
  isResending = false;
  isCodeLocked = false;
  resendCooldown = 0;

  private serverErrors: Partial<Record<CodeControlName, string>> = {};
  private cooldownTimer?: ReturnType<typeof setInterval>;

  constructor() {
    this.form.controls.code.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.clearServerError('code'));
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['initialCode'] && this.initialCode) {
      this.form.controls.code.setValue(this.initialCode);
    }
  }

  ngOnDestroy(): void {
    this.stopCooldown();
  }

  get channelLabel(): string {
    return this.purpose === 'email' ? 'email address' : 'phone number';
  }

  get maskedTarget(): string {
    return this.purpose === 'email' ? this.maskEmail(this.target) : this.maskPhone(this.target);
  }

  get resendLabel(): string {
    return this.resendCooldown > 0 ? `Resend in ${this.resendCooldown}s` : 'Resend code';
  }

  confirmCode(): void {
    if (this.isSubmitting || this.isCodeLocked) {
      return;
    }

    this.formMessage = '';
    this.serverErrors = {};

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.messageType = 'warning';
      this.formMessage = 'Enter the 6-digit code from the message.';
      return;
    }

    const { code } = this.form.getRawValue();
    const request: ConfirmCode = { code: code.trim() };
    this.isSubmitting = true;

    this.profileApi.confirmCode(this.purpose, request)
      .pipe(
        finalize(() => {
          this.isSubmitting = false;
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => {
          this.form.reset();
          this.messageType = 'success';
          this.formMessage = this.purpose === 'email'
            ? 'Email changed successfully.'
            : 'Phone number changed successfully.';
          this.confirmed.emit();
        },
        error: (error: HttpErrorResponse) => this.handleError(error),
      });
  }

  resendCode(): void {
    if (this.isResending || this.isSubmitting || this.resendCooldown > 0) {
      return;
    }

    if (!this.target) {
      this.messageType = 'warning';
      this.formMessage = 'Reopen the change dialog to request a new code.';
      return;
    }

    this.formMessage = '';
    this.serverErrors = {};
    this.isResending = true;

    this.profileApi.requestCode(this.purpose, this.target)
      .pipe(
        finalize(() => {
          this.isResending = false;
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => {
          this.isCodeLocked = false;
          this.form.controls.code.reset('');
          this.messageType = 'success';
          this.formMessage = `A new code was sent to ${this.maskedTarget || this.channelLabel}.`;
          this.startCooldown(60);
        },
        error: (error: HttpErrorResponse) => this.handleError(error, 'Could not resend the code. Please try again.'),
      });
  }

  cancel(): void {
    this.cancelled.emit();
  }

  getFieldError(controlName: CodeControlName): string {
    const control = this.form.controls[controlName];
    const serverError = this.serverErrors[controlName];

    if (serverError) {
      return serverError;
    }

    if (!control.touched && !control.dirty) {
      return '';
    }

    if (control.hasError('required')) {
      return 'Please enter the code.';
    }

    if (control.hasError('pattern')) {
      return 'The code must contain exactly 6 digits.';
    }

    return '';
  }

  private handleError(error: HttpErrorResponse, fallback?: string): void {
    const code = this.getErrorCode(error);

    if (code === 'REAUTH_REQUIRED') {
      this.startReauth();
      return;
    }

    if (code === 'TOO_MANY_REQUESTS') {
      this.startCooldown(60);
    }

    if (code === 'INVALID_CODE') {
      this.serverErrors.code = 'Invalid or expired code.';
      this.form.controls.code.markAsTouched();
      this.formMessage = '';
      return;
    }

    if (code === 'TOO_MANY_ATTEMPTS') {
      this.isCodeLocked = true;
    }

    this.messageType = 'danger';
    this.formMessage = this.getErrorMessage(code, error, fallback);
  }

  private startReauth(): void {
    savePendingConfirmation(this.purpose, this.target, this.form.getRawValue().code);

    this.messageType = 'warning';
    this.formMessage = 'For your security, sign in again to finish the change.';

    void this.keycloak.login({ prompt: 'login' }).catch(() => {
      this.messageType = 'danger';
      this.formMessage = 'Could not start sign-in. Please try again.';
    });
  }

  private getErrorCode(error: HttpErrorResponse): string | undefined {
    const problem = error.error as ApiProblem | null | undefined;
    return problem?.title ?? problem?.code ?? problem?.extensions?.code;
  }

  private getErrorMessage(code: string | undefined, error: HttpErrorResponse, fallback?: string): string {
    switch (code) {
      case 'TOO_MANY_ATTEMPTS':
        return 'Too many attempts. Request a new code.';
      case 'TOO_MANY_REQUESTS':
        return 'Please wait before requesting a new code.';
      case 'DAILY_LIMIT_EXCEEDED':
        return 'Daily limit reached. Try again tomorrow.';
      case 'CONFIRM_IN_PROGRESS':
        return 'A confirmation is already in progress. Please wait.';
      case 'USER_UNAVAILABLE':
        return 'User not found or not available.';
      case 'EMAIL_CHANGE_FAILED':
        return 'Email change failed. Please try again.';
      case 'PHONE_CHANGE_FAILED':
        return 'Phone change failed. Please try again.';
      default:
        if (error.status === 0) {
          return 'Unable to connect to the server. Check your network connection.';
        }
        if (error.status === 401) {
          return 'Your session has expired. Please sign in again.';
        }
        if (error.status === 403) {
          return 'This action requires a fresh sign-in. Please sign in again.';
        }
        if (error.status === 429) {
          return 'Too many requests. Please try again later.';
        }
        if (error.status >= 500) {
          return 'A server error occurred. Please try again later.';
        }
        return fallback ?? (this.purpose === 'email'
          ? 'Email change failed. Please try again.'
          : 'Phone number change failed. Please try again.');
    }
  }

  private startCooldown(seconds: number): void {
    this.stopCooldown();
    this.resendCooldown = seconds;

    this.cooldownTimer = setInterval(() => {
      this.resendCooldown -= 1;
      if (this.resendCooldown <= 0) {
        this.stopCooldown();
      }
    }, 1000);
  }

  private stopCooldown(): void {
    if (this.cooldownTimer) {
      clearInterval(this.cooldownTimer);
      this.cooldownTimer = undefined;
    }

    this.resendCooldown = Math.max(this.resendCooldown, 0);
  }

  private clearServerError(controlName: CodeControlName): void {
    delete this.serverErrors[controlName];
    this.formMessage = '';
  }

  private maskEmail(email: string): string {
    if (!email) {
      return '';
    }

    const [localPart, domain] = email.split('@');
    if (!domain) {
      return email;
    }

    const visible = localPart.slice(0, Math.min(2, localPart.length));
    const hidden = '*'.repeat(Math.max(localPart.length - visible.length, 1));
    return `${visible}${hidden}@${domain}`;
  }

  private maskPhone(phone: string): string {
    if (phone.length <= 4) {
      return phone;
    }

    const hiddenLength = Math.max(phone.length - 7, 1);
    return `${phone.slice(0, 3)}${'*'.repeat(hiddenLength)}${phone.slice(-4)}`;
  }
}
