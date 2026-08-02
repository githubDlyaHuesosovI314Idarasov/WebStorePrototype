import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserStoreProfileComponent } from './user-store-profile-component';

describe('UserStoreProfileComponent', () => {
  let component: UserStoreProfileComponent;
  let fixture: ComponentFixture<UserStoreProfileComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserStoreProfileComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserStoreProfileComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
