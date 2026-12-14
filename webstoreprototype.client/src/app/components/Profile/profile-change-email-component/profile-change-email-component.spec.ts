import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import Keycloak from 'keycloak-js';
import { ProfileChangeEmailComponent } from './profile-change-email-component';

describe('ProfileChangeEmailComponent', () => {
  let component: ProfileChangeEmailComponent;
  let fixture: ComponentFixture<ProfileChangeEmailComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProfileChangeEmailComponent],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: Keycloak, useValue: { login: () => Promise.resolve() } },
      ],
    })
      .compileComponents();

    fixture = TestBed.createComponent(ProfileChangeEmailComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
