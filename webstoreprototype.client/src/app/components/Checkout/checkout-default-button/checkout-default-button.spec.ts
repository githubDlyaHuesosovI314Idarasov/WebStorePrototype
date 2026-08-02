import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CheckoutDefaultButton } from './checkout-default-button';

describe('CheckoutDefaultButton', () => {
  let component: CheckoutDefaultButton;
  let fixture: ComponentFixture<CheckoutDefaultButton>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CheckoutDefaultButton]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CheckoutDefaultButton);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
