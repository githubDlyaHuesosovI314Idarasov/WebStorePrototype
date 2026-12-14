import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import Keycloak from 'keycloak-js';
import { ProfileChangePhoneNumberFormComponent } from './profile-change-phone-number-form-component';

describe('ProfileChangePhoneNumberFormComponent', () => {
  let component: ProfileChangePhoneNumberFormComponent;
  let fixture: ComponentFixture<ProfileChangePhoneNumberFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProfileChangePhoneNumberFormComponent],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: Keycloak, useValue: { login: () => Promise.resolve() } },
      ],
    })
      .compileComponents();

    fixture = TestBed.createComponent(ProfileChangePhoneNumberFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
