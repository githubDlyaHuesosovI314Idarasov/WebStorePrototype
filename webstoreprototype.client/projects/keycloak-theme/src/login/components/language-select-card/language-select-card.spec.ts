import { ComponentFixture, TestBed } from '@angular/core/testing';
import { LanguageSelectCard } from './language-select-card';

describe('LanguageSelectCard', () => {
  let component: LanguageSelectCard;
  let fixture: ComponentFixture<LanguageSelectCard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LanguageSelectCard]
    })
      .compileComponents();

    fixture = TestBed.createComponent(LanguageSelectCard);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
