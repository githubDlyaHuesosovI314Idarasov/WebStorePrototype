import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserStoreChatComponent } from './user-store-chat-component';

describe('UserStoreChatComponent', () => {
  let component: UserStoreChatComponent;
  let fixture: ComponentFixture<UserStoreChatComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserStoreChatComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserStoreChatComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
