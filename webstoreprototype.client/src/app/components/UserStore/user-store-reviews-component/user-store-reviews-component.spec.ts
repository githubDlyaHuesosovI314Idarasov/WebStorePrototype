import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserStoreReviewsComponent } from './user-store-reviews-component';

describe('UserStoreReviewsComponent', () => {
  let component: UserStoreReviewsComponent;
  let fixture: ComponentFixture<UserStoreReviewsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserStoreReviewsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserStoreReviewsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
