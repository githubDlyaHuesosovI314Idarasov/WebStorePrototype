import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserStoreManagementComponent } from './user-store-management-component';

describe('UserStoreManagementComponent', () => {
  let component: UserStoreManagementComponent;
  let fixture: ComponentFixture<UserStoreManagementComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserStoreManagementComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserStoreManagementComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
