import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserStoreProductsComponent } from './user-store-products-component';

describe('UserStoreProductsComponent', () => {
  let component: UserStoreProductsComponent;
  let fixture: ComponentFixture<UserStoreProductsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserStoreProductsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserStoreProductsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
