import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProfileChangePhoneNumberFormComponent } from './profile-change-phone-number-form-component';

describe('ProfileChangePhoneNumberFormComponent', () => {
  let component: ProfileChangePhoneNumberFormComponent;
  let fixture: ComponentFixture<ProfileChangePhoneNumberFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProfileChangePhoneNumberFormComponent]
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
