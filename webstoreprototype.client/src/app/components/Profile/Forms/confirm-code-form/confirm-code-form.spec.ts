import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import Keycloak from 'keycloak-js';
import { of } from 'rxjs';
import { ProfileService } from '../../../../services/profile-service/profile-service';
import { ConfirmCodeForm } from './confirm-code-form';

describe('ConfirmCodeForm', () => {
  let component: ConfirmCodeForm;
  let fixture: ComponentFixture<ConfirmCodeForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ConfirmCodeForm],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: Keycloak, useValue: { login: () => Promise.resolve() } },
      ],
    })
      .compileComponents();

    fixture = TestBed.createComponent(ConfirmCodeForm);
    fixture.componentRef.setInput('purpose', 'email');
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should confirm the code through the selected channel', () => {
    const profileApi = TestBed.inject(ProfileService);
    const confirmSpy = spyOn(profileApi, 'confirmCode').and.returnValue(of(void 0));
    const confirmedSpy = spyOn(component.confirmed, 'emit');

    component.form.controls.code.setValue('123456');
    component.confirmCode();

    expect(confirmSpy).toHaveBeenCalledWith('email', { code: '123456' });
    expect(confirmedSpy).toHaveBeenCalled();
  });
});
