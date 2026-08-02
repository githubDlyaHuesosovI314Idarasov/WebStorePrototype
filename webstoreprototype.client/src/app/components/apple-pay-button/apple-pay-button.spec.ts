import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ApplePayButton } from './apple-pay-button';

describe('ApplePayButton', () => {
  let component: ApplePayButton;
  let fixture: ComponentFixture<ApplePayButton>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ApplePayButton]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ApplePayButton);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
