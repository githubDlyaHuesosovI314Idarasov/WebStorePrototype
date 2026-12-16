import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import Keycloak from 'keycloak-js';
import { ProfileChangeEmailFormComponent } from './profile-change-email-form-component';

describe('ProfileChangeEmailFormComponent', () => {
  let component: ProfileChangeEmailFormComponent;
  let fixture: ComponentFixture<ProfileChangeEmailFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProfileChangeEmailFormComponent],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: Keycloak, useValue: { login: () => Promise.resolve() } },
      ],
    })
      .compileComponents();

    fixture = TestBed.createComponent(ProfileChangeEmailFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
