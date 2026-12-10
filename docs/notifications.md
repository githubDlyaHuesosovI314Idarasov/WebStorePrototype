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
| `Brevo` | Отправляет через Brevo (`POST https://api.brevo.com/v3/smtp/email`, заголовок `api-key`) | Development и Production |
| `BrevoWithOutbox` | Сначала outbox, затем Brevo; сбой Brevo только логируется | только Development |

Если `Mode` пустой, режим выбирается автоматически:

- **Development**: есть `Email:Endpoint` → `HttpWithOutbox`; иначе есть `Email:BrevoApiKey`
  → `BrevoWithOutbox`; иначе `Fake`;
- **вне Development**: есть `Email:Endpoint` → `Http`; иначе есть `Email:BrevoApiKey` → `Brevo`.

Явно заданный `Mode` всегда важнее автоопределения. Если заданы и Endpoint, и Brevo-ключ,
при пустом `Mode` выбирается HTTP-режим — он более специфичный.

Вне Development `Fake` и `*WithOutbox` запрещены: приложение не стартует. Если реальный
провайдер не настроен (нет `Email:Endpoint`, нет `Email:BrevoApiKey`, нет
`Sms:AccountSid/AuthToken/FromNumber`), приложение тоже не стартует — так продакшен
не остаётся без доставки кодов.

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
EMAIL_ENDPOINT=      # Email:Endpoint, абсолютный URL для режима Http
EMAIL_API_KEY=       # Email:ApiKey, уходит как Bearer в режиме Http
BREVO_API_KEY=       # Email:BrevoApiKey, ключ вида xkeysib-xxxxxxxxx
EMAIL_FROM=          # Email:From, адрес проверенного отправителя в Brevo
EMAIL_FROM_NAME=     # Email:FromName, необязательное имя отправителя
# Email:BrevoBaseUrl  по умолчанию https://api.brevo.com
```

`EMAIL_FROM` принимает и `"WebStore <no-reply@example.com>"`, и просто адрес: если имя
не указано в строке, берётся `EMAIL_FROM_NAME`.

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
(`%TEMP%\webstore-dev-outbox\sms.log`).

## 4. Подключение Brevo (работает без своего домена)

Brevo — самый простой вариант, который позволяет слать письма **любым** получателям,
не покупая домен: достаточно подтвердить адрес отправителя кодом.

1. Зарегистрироваться на https://www.brevo.com (бесплатный тариф: 300 писем в сутки,
   карта не требуется). Аккаунт может пройти ручную проверку перед включением отправки.
2. Подтвердить отправителя: **Settings → Senders → Add a sender**, указать имя и адрес
   (подойдёт обычный Gmail). Brevo пришлёт на этот адрес 6-значный код — ввести его
   и нажать **Verify sender**. Без этого шага API вернёт ошибку про недопустимого
   отправителя.
3. Создать API-ключ: **Settings → SMTP & API → API Keys & MCP → Generate API key**
   (потребуется код подтверждения). Настройки ключа:
   - **Key name**: `webstore-prototype-server` — чтобы потом было понятно, кто им пользуется;
   - **Expiry**: 1 year (или без срока; ключ всё равно деактивируется после 90 дней
     без успешных вызовов);
   - **Access**: `Restricted`;
   - **Permissions**: `Transactional email → All`, все остальные ресурсы — `None`.
     Отправка письма — это `POST`, поэтому `Read` не подойдёт; при нехватке прав Brevo
     отвечает `Access denied for resource`. Разрешение `Email campaigns` не нужно.
   Ключ вида `xkeysib-xxxxxxxxx` показывается **один раз** — сразу скопировать в `.env`.
4. Заполнить `.env`:

```ini
EMAIL_MODE=Brevo             # или оставить пустым — выберется автоматически
BREVO_API_KEY=xkeysib-xxxxxxxxx
EMAIL_FROM=your-address@gmail.com
EMAIL_FROM_NAME=WebStore
```

`EMAIL_FROM` должен **совпадать с подтверждённым отправителем** в Brevo. Домен в адресе
принадлежать вам не обязан — проверяется сам ящик.

5. Перезапустить и проверить:

```bash
docker compose up -d --build webstoreprototype.server
docker compose logs -f webstoreprototype.server
```

В логах после запроса кода/смены телефона будет `Email handed to Brevo.`, а письмо —
в **Transactional → Logs** дашборда Brevo. В Development при пустом `Mode` и заданном
`BREVO_API_KEY` письмо сначала попадёт в outbox, затем уйдёт в Brevo; сбой Brevo
не скроет письмо из outbox.

Контракт Brevo, который использует шлюз:

```http
POST https://api.brevo.com/v3/smtp/email
api-key: xkeysib-xxxxxxxxx
accept: application/json
content-type: application/json

{ "sender": { "name": "WebStore", "email": "your-address@gmail.com" },
  "to": [ { "email": "user@example.com" } ],
  "subject": "WebStore: Phone Number Changed",
  "textContent": "..." }
```

Успешный ответ — `201 Created` с `messageId`.

### Ограничения бесплатного Brevo

- **300 писем в сутки.** Для кодов подтверждения этого достаточно с запасом.
- Бесплатный домен (`gmail.com`, `yahoo.com`) **нельзя аутентифицировать**: Brevo
  показывает предупреждение по DKIM/DMARC, письма чаще попадают в спам. Для прототипа
  и демо это приемлемо, для реальных пользователей — нет.
- В подвале письма может быть отметка Brevo, а аккаунт — проверяться вручную.
- Когда появится домен: **Senders → Authenticate domain** (Brevo code, DKIM, DMARC),
  затем поменять `EMAIL_FROM` на адрес этого домена. Код при этом не меняется.

## 5. Ограничения и безопасность

- Текст SMS и email содержит код подтверждения, поэтому **тела сообщений не логируются**.
- `TwilioSmsGateway` и `BrevoEmailGateway` при ошибке логируют только HTTP-статус:
  тело ответа провайдера может содержать номер или адрес получателя.
- Автоматических повторов отправки нет: повтор кода делает пользователь через эндпоинт
  `request`, иначе можно дважды списать деньги и дважды доставить SMS.
- Ключ Brevo даёт право отправлять письма от подтверждённого отправителя: при утечке
  отозвать его в **SMTP & API → API Keys** и выпустить новый, затем обновить `.env`.
- Для продакшена номер отправителя и шаблон сообщения согласуются с правилами страны
  (в некоторых странах нужна регистрация Sender ID).
