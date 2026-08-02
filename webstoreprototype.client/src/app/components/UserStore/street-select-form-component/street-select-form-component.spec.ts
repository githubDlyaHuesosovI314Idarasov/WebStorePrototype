import { ComponentFixture, TestBed } from '@angular/core/testing';

import { StreetSelectFormComponent } from './street-select-form-component';

describe('StreetSelectFormComponent', () => {
  let component: StreetSelectFormComponent;
  let fixture: ComponentFixture<StreetSelectFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StreetSelectFormComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(StreetSelectFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
