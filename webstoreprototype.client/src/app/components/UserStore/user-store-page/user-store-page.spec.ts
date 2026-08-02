import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserStorePage } from './user-store-page';

describe('UserStorePage', () => {
  let component: UserStorePage;
  let fixture: ComponentFixture<UserStorePage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserStorePage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserStorePage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
