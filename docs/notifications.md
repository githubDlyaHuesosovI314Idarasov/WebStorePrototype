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
| `Resend` | Отправляет через Resend (`POST https://api.resend.com/emails`, Bearer `Email:ResendApiKey`) | Development и Production |
| `ResendWithOutbox` | Сначала outbox, затем Resend; сбой Resend только логируется | только Development |

Если `Mode` пустой, режим выбирается автоматически:

- **Development**: есть `Email:Endpoint` → `HttpWithOutbox`; иначе есть `Email:ResendApiKey`
  → `ResendWithOutbox`; иначе `Fake`;
- **вне Development**: есть `Email:Endpoint` → `Http`; иначе есть `Email:ResendApiKey` → `Resend`.

Явно заданный `Mode` всегда важнее автоопределения. Если заданы и Endpoint, и Resend-ключ,
при пустом `Mode` выбирается HTTP-режим — он более специфичный.

Вне Development `Fake` и `*WithOutbox` запрещены: приложение не стартует. Если реальный
провайдер не настроен (нет `Email:Endpoint`, нет `Email:ResendApiKey`, нет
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
RESEND_API_KEY=      # Email:ResendApiKey, ключ вида re_xxxxxxxxx
EMAIL_FROM=no-reply@webstore.local   # для Resend — адрес на проверенном домене
# Email:ResendBaseUrl  по умолчанию https://api.resend.com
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
(`%TEMP%\webstore-dev-outbox\sms.log`).

## 4. Подключение Resend (после регистрации)

1. Зарегистрироваться на https://resend.com (бесплатный тариф: 3 000 писем в месяц,
   не более 100 в сутки; карта не требуется).
2. Создать API key: **API Keys → Create API Key**, права на отправку (Sending access).
   Ключ выглядит как `re_xxxxxxxxx` — это секрет, в чат и репозиторий его не копировать.
3. Добавить домен: **Domains → Add Domain**, указать домен и прописать DNS-записи
   (SPF, DKIM), которые покажет Resend, затем дождаться статуса **Verified**.
   Без проверенного домена Resend не отправит письмо произвольному получателю.
   Подробная настройка DNS — в подразделе ниже.
4. Пока домена нет, можно тестировать с адреса `onboarding@resend.dev`, но только
   **на email, привязанный к аккаунту Resend**. На чужие адреса придёт `403`.
5. Заполнить `.env`:

```ini
EMAIL_MODE=Resend            # или оставить пустым — выберется автоматически
RESEND_API_KEY=re_xxxxxxxxx
EMAIL_FROM=WebStore <no-reply@your-domain.com>
```

`EMAIL_FROM` может содержать имя отправителя: `WebStore <no-reply@your-domain.com>`.
Адрес должен быть на домене, проверенном в Resend.

6. Перезапустить и проверить:

```bash
docker compose up -d --build webstoreprototype.server
docker compose logs -f webstoreprototype.server
```

В логах после запроса кода/смены телефона будет `Email handed to Resend.`, а в
**Emails** дашборда Resend — запись о письме. В Development при пустом `Mode`
и заданном `RESEND_API_KEY` письмо сначала попадёт в outbox, затем уйдёт в Resend;
сбой Resend не скроет письмо из outbox.

### DNS для Resend: Cloudflare и другие регистраторы

Главное правило: значения записей берутся **из Resend → Domains → ваш домен → Records**,
а не из примеров. Они зависят от региона и аккаунта.

- Resend для отправки использует поддомен `send.<домен>` (Return-Path для отчётов
  о bounce/complaint) и `resend._domainkey.<домен>` (DKIM). Корневые MX-записи
  (`example.com MX ...`) трогать не нужно: они отвечают за входящую почту.
- Для доменов, созданных после августа 2026, Resend может выдать **CNAME** вместо пары
  MX+TXT. Всегда добавляйте ровно те типы, которые показывает дашборд.
- TTL — `Auto` (Cloudflare) или `3600`, если регистратор требует число.
- Имя записи в Cloudflare указывается **без зоны**: для домена `notifications.example.com`
  записи `send.notifications.example.com` и `resend._domainkey.notifications.example.com`
  вводятся как `send.notifications` и `resend._domainkey.notifications`.
  Если вставить полное имя, Cloudflare добавит зону второй раз.
- CNAME нельзя включать в проксирование Cloudflare (**Proxy status → DNS only**,
  серая тучка), иначе проверка домена не пройдёт. У MX и TXT проксирования нет.

**Cloudflare, вручную:**

1. Открыть **DNS → Records → Add record**.
2. MX: Type `MX`, Name `send`, Mail Server = Content из Resend,
   Priority `10` (если 10 занят — `20`/`30`), TTL `Auto`.
3. TXT SPF: Type `TXT`, Name `send`, Content = значение из Resend,
   обычно `v=spf1 include:amazonses.com ~all`, TTL `Auto`.
4. TXT DKIM: Type `TXT`, Name `resend._domainkey`, Content = `p=...` из Resend.
5. Если Resend показывает CNAME: Type `CNAME`, Name как в дашборде,
   Target = значение из Resend, **Proxy status: DNS only**.
6. Не создавать второй SPF на том же имени. Если SPF уже есть на корне
   (`example.com TXT v=spf1 ...`), его не трогаем: SPF Resend живёт на `send`.
7. После верификации добавить DMARC: Type `TXT`, Name `_dmarc`,
   Content `v=DMARC1; p=none; rua=mailto:dmarc@example.com;`.
   Когда убедитесь, что письма проходят, можно ужесточить до `quarantine`/`reject`.

**Другие регистраторы** (Namecheap, GoDaddy, Route 53, IONOS и т.п.) используют те же
поля, отличаются только названия:

| Поле Resend | Cloudflare | Namecheap | Route 53 |
|---|---|---|---|
| Type | Type | Type | Record type |
| Name | Name (без зоны) | Host (без зоны) | Record name (полное, с точкой) |
| Content | Content | Value | Value (TXT в кавычках) |
| Priority | Priority | Priority (отдельное поле) | в значении MX |
| TTL | Auto | Automatic | 300/3600 |

**Проверка и типовые ошибки:**

- Подождать 15–30 минут; статус домена в Resend должен стать **Verified**.
- Проверить публикацию записей: https://dns.email/ (или `nslookup -type=TXT ...`).
- Через 72 часа без результата — **Restart verification** в Resend.
- `403 domain mismatch` — `EMAIL_FROM` не на том домене, который проверен
  (проверяли `notifications.example.com`, а шлёте с `@example.com`).
- Домен не верифицируется — чаще всего полное имя в поле Name, включённый proxy
  у CNAME или опечатка в DKIM.
- `403` при отправке на чужой адрес с `onboarding@resend.dev` — это ограничение
  тестового домена, нужен свой проверенный домен.

Контракт Resend, который использует шлюз:

```http
POST https://api.resend.com/emails
Authorization: Bearer re_xxxxxxxxx
Content-Type: application/json

{ "from": "WebStore <no-reply@your-domain.com>",
  "to": ["user@example.com"],
  "subject": "WebStore: Phone Number Changed",
  "text": "..." }
```

## 5. Ограничения и безопасность

- Текст SMS и email содержит код подтверждения, поэтому **тела сообщений не логируются**.
- `TwilioSmsGateway` и `ResendEmailGateway` при ошибке логируют только HTTP-статус:
  тело ответа провайдера может содержать номер или адрес получателя.
- Автоматических повторов отправки нет: повтор кода делает пользователь через эндпоинт
  `request`, иначе можно дважды списать деньги и дважды доставить SMS.
- Ключ Resend даёт право отправлять письма от вашего домена: при утечке отозвать его
  в **API Keys** и выпустить новый, затем обновить `.env`.
- Для продакшена номер отправителя и шаблон сообщения согласуются с правилами страны
  (в некоторых странах нужна регистрация Sender ID).
