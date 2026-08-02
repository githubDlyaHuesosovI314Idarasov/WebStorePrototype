import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserStoreDeliveryServicesComponent } from './user-store-delivery-services-component';

describe('UserStoreDeliveryServicesComponent', () => {
  let component: UserStoreDeliveryServicesComponent;
  let fixture: ComponentFixture<UserStoreDeliveryServicesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserStoreDeliveryServicesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserStoreDeliveryServicesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
