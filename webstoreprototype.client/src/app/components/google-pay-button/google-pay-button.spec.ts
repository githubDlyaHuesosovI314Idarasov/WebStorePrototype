import { ComponentFixture, TestBed } from '@angular/core/testing';

import { GooglePayButton } from './google-pay-button';

describe('GooglePayButton', () => {
  let component: GooglePayButton;
  let fixture: ComponentFixture<GooglePayButton>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GooglePayButton]
    })
    .compileComponents();

    fixture = TestBed.createComponent(GooglePayButton);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
