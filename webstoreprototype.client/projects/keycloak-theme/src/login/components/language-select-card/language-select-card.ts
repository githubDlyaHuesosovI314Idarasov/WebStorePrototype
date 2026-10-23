import { Component, inject } from '@angular/core';
import { LOGIN_I18N } from '@keycloakify/angular/login/tokens/i18n';
import { I18n } from 'keycloakify/login/i18n';

@Component({
  imports: [],
  selector: 'kc-language-select-card',
  styleUrl: './language-select-card.sass',
  templateUrl: './language-select-card.html',
})
export class LanguageSelectCard {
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
