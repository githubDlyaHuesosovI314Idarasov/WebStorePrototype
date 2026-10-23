import { Component } from '@angular/core';
import { OffCanvasComponent } from '../off-canvas-component/off-canvas-component';
import { LanguageSelectCard } from '../language-select-card/language-select-card';
import logoPng from '../../../../../../src/assets/icon.svg';
import { LanguageSelectComponent } from '../language-select-component/language-select-component';
@Component({
  imports: [OffCanvasComponent, LanguageSelectComponent],
  selector: 'kc-navbar-component',
  styleUrl: './navbar-component.sass',
  templateUrl: './navbar-component.html',
})
export class NavbarComponent {
  logoPng = logoPng;
}
