import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ChangePasswordRequest } from '../../interfaces/forms/change-password-request';
import { EmailChangeRequest } from '../../interfaces/forms/email-change-request';
import { PhoneChangeRequest } from '../../interfaces/forms/phone-change-request';
import { ConfirmCode } from '../../interfaces/forms/confirm-code';
import { VerificationChannel } from '../../interfaces/forms/verification-channel';
import { UpdateProfileRequest } from '../../interfaces/forms/update-profile-request';

@Injectable({
  providedIn: 'root',
})
export class ProfileService {

  private readonly baseUrl = 'http://localhost:5000/api/profile';
  private readonly http = inject(HttpClient);

  updateProfile(request: UpdateProfileRequest) : Observable<void>{
    return this.http.put<void>(`${this.baseUrl}/me`, request);
  }

  changePassword(request: ChangePasswordRequest) : Observable<void>{
    return this.http.put<void>(`${this.baseUrl}/password-reset`, request);
  }

  requestCode(channel: VerificationChannel, target: string): Observable<void> {
    const body = channel === 'email'
      ? { newEmail: target }
      : { newPhoneNumber: target };

    return this.http.post<void>(`${this.baseUrl}/${channel}/request`, body);
  }

  confirmCode(channel: VerificationChannel, code: ConfirmCode): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${channel}/confirm`, code);
  }

  requestEmailChange(request: EmailChangeRequest) : Observable<void>{
    return this.requestCode('email', request.newEmail);
  }

  requestPhoneChange(request: PhoneChangeRequest) : Observable<void>{
    return this.requestCode('phone', request.newPhoneNumber);
  }

  confirmEmailChange(code: ConfirmCode) : Observable<void>{
    return this.confirmCode('email', code);
  }

  confirmPhoneChange(code: ConfirmCode) : Observable<void>{
    return this.confirmCode('phone', code);
  }

}
