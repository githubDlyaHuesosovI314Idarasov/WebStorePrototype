import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CheckoutPaymentServicesComponent } from './checkout-payment-services-component';

describe('CheckoutPaymentServicesComponent', () => {
  let component: CheckoutPaymentServicesComponent;
  let fixture: ComponentFixture<CheckoutPaymentServicesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CheckoutPaymentServicesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CheckoutPaymentServicesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
