import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserStoreProfileAddressForm } from './user-store-profile-address-form';

describe('UserStoreProfileAddressForm', () => {
  let component: UserStoreProfileAddressForm;
  let fixture: ComponentFixture<UserStoreProfileAddressForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserStoreProfileAddressForm]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserStoreProfileAddressForm);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
