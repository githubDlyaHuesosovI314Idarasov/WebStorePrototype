import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import Keycloak from 'keycloak-js';
import { ProfileChangePhoneNumberComponent } from './profile-change-phone-number-component';

describe('ProfileChangePhoneNumberComponent', () => {
  let component: ProfileChangePhoneNumberComponent;
  let fixture: ComponentFixture<ProfileChangePhoneNumberComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProfileChangePhoneNumberComponent],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: Keycloak, useValue: { login: () => Promise.resolve() } },
      ],
    })
      .compileComponents();

    fixture = TestBed.createComponent(ProfileChangePhoneNumberComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
