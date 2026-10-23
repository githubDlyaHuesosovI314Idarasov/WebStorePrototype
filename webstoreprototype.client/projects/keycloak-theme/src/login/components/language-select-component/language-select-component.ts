import { Component, inject } from '@angular/core';
import { I18n } from '../../i18n';
import { LOGIN_I18N } from '@keycloakify/angular/login/tokens/i18n';
@Component({
  imports: [],
  selector: 'kc-language-select-component',
  styleUrl: './language-select-component.sass',
  templateUrl: './language-select-component.html',
})
export class LanguageSelectComponent {

  i18n = inject<I18n>(LOGIN_I18N);
  
  onLanguageChange(event: Event): void {
      const selectedTag = (event.target as HTMLSelectElement).value;
      const selectedLanguage = this.i18n.enabledLanguages.find(
          entry => entry.languageTag === selectedTag
      );
      if (selectedLanguage) {
          window.location.href = selectedLanguage.href;
      }
  }
}

