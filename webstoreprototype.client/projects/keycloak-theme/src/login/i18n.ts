/* eslint-disable @typescript-eslint/no-unused-vars */
import { i18nBuilder } from '@keycloakify/angular/login';
import type { ThemeName } from '../kc.gen';

/** @see: https://docs.keycloakify.dev/features/i18n */
const { getI18n, ofTypeI18n } = i18nBuilder.withThemeName<ThemeName>().withCustomTranslations({
    en: {
        backToLogin: "Back To Login",
        smsAuthText: "Your SMS code is %1$s and is valid for %2$d minutes.",
        smsAuthTitle: "SMS Code",
        smsAuthLabel: "Code",
        smsAuthInstruction: "Enter the code we sent to your device.",
        smsAuthSmsNotSent: "The SMS could not be sent, because of {0}",
        smsAuthCodeExpired: "The code has expired.",
        smsAuthCodeInvalid: "Invalid code entered, please enter it again."
    },
    uk: {
        backToLogin: "Повернутися до входу",
        smsAuthText: "Ваш SMS-код - %1$s є дійним %2$d хвилин(-и).",
        smsAuthTitle: "SMS код",
        smsAuthLabel: "Код",
        smsAuthInstruction: "Введіть код, який ми відправили на ваш пристрій.",
        smsAuthSmsNotSent: "SMS повідомлення не відправленно через {0}",
        smsAuthCodeExpired: "Термін дії кода минув.",
        smsAuthCodeInvalid: "Введений неправильний код, будь ласка введіть ще раз."
    }

}).build();

type I18n = typeof ofTypeI18n;

export { getI18n, type I18n };
