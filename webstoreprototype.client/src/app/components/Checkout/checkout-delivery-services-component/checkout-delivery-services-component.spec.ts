import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CheckoutDeliveryServicesComponent } from './checkout-delivery-services-component';

describe('CheckoutDeliveryServicesComponent', () => {
  let component: CheckoutDeliveryServicesComponent;
  let fixture: ComponentFixture<CheckoutDeliveryServicesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CheckoutDeliveryServicesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CheckoutDeliveryServicesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
