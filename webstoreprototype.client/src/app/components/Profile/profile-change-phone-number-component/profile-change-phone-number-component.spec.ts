import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProfileChangePhoneNumberComponent } from './profile-change-phone-number-component';

describe('ProfileChangePhoneNumberComponent', () => {
  let component: ProfileChangePhoneNumberComponent;
  let fixture: ComponentFixture<ProfileChangePhoneNumberComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProfileChangePhoneNumberComponent]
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
