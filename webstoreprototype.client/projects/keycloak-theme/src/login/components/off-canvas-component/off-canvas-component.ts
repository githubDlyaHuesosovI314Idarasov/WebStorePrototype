import { Component } from '@angular/core';
import { OffCanvasLanguageSelectComponent } from '../off-canvas-language-select-component/off-canvas-language-select-component';

@Component({
  imports: [OffCanvasLanguageSelectComponent],
  selector: 'kc-off-canvas-component',
  styleUrl: './off-canvas-component.sass',
  templateUrl: './off-canvas-component.html',
})
export class OffCanvasComponent {
}
