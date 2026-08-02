import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserStoreProfileViewComponent } from './user-store-profile-view-component';

describe('UserStoreProfileViewComponent', () => {
  let component: UserStoreProfileViewComponent;
  let fixture: ComponentFixture<UserStoreProfileViewComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserStoreProfileViewComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserStoreProfileViewComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
