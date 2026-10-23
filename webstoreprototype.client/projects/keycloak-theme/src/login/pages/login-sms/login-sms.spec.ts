import { ComponentFixture, TestBed } from '@angular/core/testing';
import { LoginSms } from './login-sms';

describe('LoginSms', () => {
  let component: LoginSms;
  let fixture: ComponentFixture<LoginSms>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LoginSms]
    })
      .compileComponents();

    fixture = TestBed.createComponent(LoginSms);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
