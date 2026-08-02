import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserStoreContentComponent } from './user-store-content-component';

describe('UserStoreContentComponent', () => {
  let component: UserStoreContentComponent;
  let fixture: ComponentFixture<UserStoreContentComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserStoreContentComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserStoreContentComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
