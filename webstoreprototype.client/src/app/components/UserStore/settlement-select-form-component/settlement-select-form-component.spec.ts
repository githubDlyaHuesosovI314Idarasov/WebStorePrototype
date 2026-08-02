import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SettlementSelectFormComponent } from './settlement-select-form-component';

describe('SettlementSelectFormComponent', () => {
  let component: SettlementSelectFormComponent;
  let fixture: ComponentFixture<SettlementSelectFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SettlementSelectFormComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SettlementSelectFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
