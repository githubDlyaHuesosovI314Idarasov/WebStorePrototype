import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserStoreOrdersComponent } from './user-store-orders-component';

describe('UserStoreOrdersComponent', () => {
  let component: UserStoreOrdersComponent;
  let fixture: ComponentFixture<UserStoreOrdersComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserStoreOrdersComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserStoreOrdersComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
