import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserStorePaymentMethodsComponent } from './user-store-payment-methods-component';

describe('UserStorePaymentMethodsComponent', () => {
  let component: UserStorePaymentMethodsComponent;
  let fixture: ComponentFixture<UserStorePaymentMethodsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserStorePaymentMethodsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserStorePaymentMethodsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
