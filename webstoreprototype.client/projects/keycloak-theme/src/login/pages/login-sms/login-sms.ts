import { Component, inject, TemplateRef, viewChild } from '@angular/core';
import { getKcClsx } from 'keycloakify/login/lib/kcClsx';
import type { TemplateProps } from 'keycloakify/login/TemplateProps';
import type { KcContext } from '../../KcContext';
import type { I18n } from '../../i18n';
import { ComponentReference } from '@keycloakify/angular/login/classes/component-reference';
import { KC_LOGIN_CONTEXT } from '@keycloakify/angular/login/tokens/kc-context';
import { LOGIN_I18N } from '@keycloakify/angular/login/tokens/i18n';
import { USE_DEFAULT_CSS } from '@keycloakify/angular/lib/tokens/use-default-css';
import { LOGIN_CLASSES } from '@keycloakify/angular/login/tokens/classes';
import type { ClassKey } from 'keycloakify/login/lib/kcClsx';
import { KcClassDirective } from '@keycloakify/angular/login/directives/kc-class';
import { faInfoCircle } from '@fortawesome/free-solid-svg-icons';
import { FaIconComponent } from '@fortawesome/angular-fontawesome';

@Component({
  imports: [KcClassDirective, FaIconComponent],
  selector: 'kc-login-sms',
  styleUrl: './login-sms.sass',
  templateUrl: './login-sms.html',
})

export class LoginSms extends ComponentReference {
  faInfoCircle = faInfoCircle;
  kcContext = inject<Extract<KcContext, {pageId: 'login-sms.ftl'}>>(KC_LOGIN_CONTEXT);
  i18n = inject<I18n>(LOGIN_I18N);

  override doUseDefaultCss = inject<boolean>(USE_DEFAULT_CSS);
  override classes = inject<Partial<Record<ClassKey, string>>>(LOGIN_CLASSES);

  displayInfo = true;
  displayRequiredFields = false; // false
  displayMessage = true;

  headerNode = viewChild<TemplateRef<HTMLElement>>('headerNode');
  contentNode = viewChild<TemplateRef<HTMLElement>>('contentNode');
  infoNode = viewChild<TemplateRef<HTMLElement>>('infoNode');
}
