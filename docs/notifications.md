# SMS и email: fake, реальный провайдер и комбинированный режим

Документ описывает, как устроена отправка SMS и писем в проекте и как подключить реальные
провайдеры. Код: `WebStorePrototype.Server/Extensions/VerificationExtensions.cs`,
`WebStorePrototype.Server/Services/Gateways/`, `WebStorePrototype.Server/Models/Settings/`.

## 1. Режимы (`Sms:Mode`, `Email:Mode`)

| Режим SMS | Что делает | Где допустим |
|---|---|---|
| `Fake` | Пишет сообщение в локальный outbox `%TEMP%/webstore-dev-outbox/sms.log`, в логи код не попадает | только Development |
| `Twilio` | Отправляет через Twilio REST API | Development и Production |
| `TwilioWithOutbox` | Сначала пишет в outbox, затем отправляет через Twilio; сбой Twilio только логируется | только Development |

| Режим email | Что делает | Где допустим |
|---|---|---|
| `Fake` | Пишет письмо в outbox `%TEMP%/webstore-dev-outbox/email.log` | только Development |
| `Http` | `POST {Email:Endpoint}` с JSON `{from,to,subject,body}` и Bearer `Email:ApiKey` | Development и Production |
| `HttpWithOutbox` | Сначала outbox, затем HTTP; сбой HTTP только логируется | только Development |

Если `Mode` пустой, режим выбирается автоматически:

- **Development**: есть реальные настройки провайдера → `*WithOutbox`, иначе `Fake`;
- **вне Development**: всегда реальный режим (`Twilio` / `Http`).

Вне Development `Fake` и `*WithOutbox` запрещены: приложение не стартует. Если реальный
провайдер не настроен (нет `Email:Endpoint`, нет `Sms:AccountSid/AuthToken/FromNumber`),
приложение тоже не стартует — так продакшен не остаётся без доставки кодов.

## 2. Настройки

Переменные окружения (см. `.env.example`) и ключи конфигурации:

```ini
SMS_MODE=            # Sms:Mode, пусто = авто
TWILIO_ACCOUNT_SID=  # Sms:AccountSid, формат ACxxxxxxxx
TWILIO_AUTH_TOKEN=   # Sms:AuthToken
TWILIO_FROM_NUMBER=  # Sms:FromNumber, E.164, обязательно с '+'
# Sms:BaseUrl      по умолчанию https://api.twilio.com
# Sms:TimeoutSeconds 15

EMAIL_MODE=          # Email:Mode, пусто = авто
EMAIL_ENDPOINT=      # Email:Endpoint, абсолютный URL
EMAIL_API_KEY=       # Email:ApiKey, уходит как Bearer
EMAIL_FROM=no-reply@webstore.local
```

Секреты хранятся только в `.env` (он в `.gitignore`) или в менеджере секретов. В репозиторий
попадает только `.env.example` с пустыми значениями.

## 3. Подключение Twilio (после регистрации)

1. Зарегистрироваться на https://www.twilio.com и подтвердить email и телефон.
2. В Console (https://console.twilio.com) открыть **Account Info** и скопировать
   **Account SID** и **Auth Token**. Auth Token — секрет, в чат и в репозиторий не копировать.
3. Купить номер: **Phone Numbers → Buy a number**, выбрать страну и возможность **SMS**.
   Номер копируется в формате E.164, например `+12025550123`.
4. Trial-аккаунт: отправка возможна только на **верифицированные номера**
   (**Phone Numbers → Verified Caller IDs**), в сообщение добавляется префикс Twilio,
   есть ограничение на число сообщений. Для тестов добавьте свой номер в Verified Caller IDs.
5. Заполнить `.env`:

```ini
SMS_MODE=
TWILIO_ACCOUNT_SID=ACxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
TWILIO_AUTH_TOKEN=<auth token>
TWILIO_FROM_NUMBER=+12025550123
```

6. Перезапустить сервис и проверить:

```bash
docker compose up -d --build webstoreprototype.server
docker compose logs -f webstoreprototype.server
```

Запрос кода на номер из Verified Caller IDs должен дать SMS, а в логах — строку
`SMS handed to Twilio.` Без Twilio-настроек в Development код будет лежать в outbox
(`%TEMP%\webstore-dev-outbox\sms.log`):

## 4. Ограничения и безопасность

- Текст SMS и email содержит код подтверждения, поэтому **тела сообщений не логируются**.
- `TwilioSmsGateway` при ошибке логирует только HTTP-статус: тело ответа Twilio может
  содержать номер получателя.
- Автоматических повторов отправки нет: повтор кода делает пользователь через эндпоинт
  `request`, иначе можно дважды списать деньги и дважды доставить SMS.
- Для продакшена номер отправителя и шаблон сообщения согласуются с правилами страны
  (в некоторых странах нужна регистрация Sender ID).
