import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserStoreProfileEditComponent } from './user-store-profile-edit-component';

describe('UserStoreProfileEditComponent', () => {
  let component: UserStoreProfileEditComponent;
  let fixture: ComponentFixture<UserStoreProfileEditComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserStoreProfileEditComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserStoreProfileEditComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
