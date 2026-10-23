import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OffCanvasLanguageSelectComponent } from './off-canvas-language-select-component';

describe('OffCanvasLanguageSelectComponent', () => {
  let component: OffCanvasLanguageSelectComponent;
  let fixture: ComponentFixture<OffCanvasLanguageSelectComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OffCanvasLanguageSelectComponent]
    })
      .compileComponents();

    fixture = TestBed.createComponent(OffCanvasLanguageSelectComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
