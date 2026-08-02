import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CheckoutRecipientInfoComponent } from './checkout-recipient-info-component';

describe('CheckoutRecipientInfoComponent', () => {
  let component: CheckoutRecipientInfoComponent;
  let fixture: ComponentFixture<CheckoutRecipientInfoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CheckoutRecipientInfoComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CheckoutRecipientInfoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
