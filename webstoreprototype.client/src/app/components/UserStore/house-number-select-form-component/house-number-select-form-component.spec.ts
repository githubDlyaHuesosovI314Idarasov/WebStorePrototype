import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HouseNumberSelectFormComponent } from './house-number-select-form-component';

describe('HouseNumberSelectFormComponent', () => {
  let component: HouseNumberSelectFormComponent;
  let fixture: ComponentFixture<HouseNumberSelectFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HouseNumberSelectFormComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(HouseNumberSelectFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
