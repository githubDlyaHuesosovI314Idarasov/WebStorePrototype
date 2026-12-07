# Keycloak: роль `profile-spi-caller` и клиент `webstore-backend`

Бэкенд вызывает SPI (`/realms/{realm}/phone-number/change-phone-number`) токеном
сервисного аккаунта. SPI проверяет, что у токена есть realm-роль `profile-spi-caller`
(`com.webmarketplace.common.ServiceCaller`). Без роли вызов возвращает `401`, без токена —
тоже `401`.

Realm проекта: `WebMarketplaceRealm`. Сейчас в экспорте realm (`keycloak/WebMarketplaceRealm-realm.json`)
этой роли и клиента `webstore-backend` нет, а `.env` указывает на клиент `web-api`.
Ниже — как создать отдельный клиент и роль. Экспорт realm вручную не правим: изменения
делаются в консоли и затем согласованно экспортируются.

## 1. Создать роль

Административная консоль (`http://localhost:8080`, realm `WebMarketplaceRealm`):

1. **Realm roles → Create role**.
2. Role name: `profile-spi-caller`, описание: `Allows calling the profile SPI endpoints`.
3. **Save**.

Роль должна быть именно **realm role**, а не client role: SPI читает `token.getRealmAccess()`.

Через `kcadm` (из контейнера):

```bash
docker compose exec keycloak /opt/keycloak/bin/kcadm.sh config credentials \
  --server http://localhost:8080 --realm master --user "$KEYCLOAK_ADMIN" --password "$KEYCLOAK_ADMIN_PASSWORD"

docker compose exec keycloak /opt/keycloak/bin/kcadm.sh create roles -r WebMarketplaceRealm \
  -s name=profile-spi-caller -s description="Allows calling the profile SPI endpoints"
```

## 2. Создать клиент `webstore-backend`

1. **Clients → Create client**.
2. General settings: Client ID `webstore-backend`, Client type **OpenID Connect**.
3. Capability config: **Client authentication On** (confidential),
   **Service accounts roles On**. Остальные флаги (Standard flow, Direct access) для этого
   клиента не нужны.
4. Login settings: пусто (пользователи через этот клиент не входят).
5. **Save**, затем на вкладке **Credentials** скопировать **Client secret** в `.env`
   как `KEYCLOAK_CLIENT_SECRET` (в репозиторий секрет не попадает).
6. Вкладка **Service accounts roles → Assign role → Filter by realm roles** →
   выбрать `profile-spi-caller` → **Assign**.

Через `kcadm`:

```bash
docker compose exec keycloak /opt/keycloak/bin/kcadm.sh create clients -r WebMarketplaceRealm \
  -s clientId=webstore-backend -s enabled=true \
  -s publicClient=false -s serviceAccountsEnabled=true \
  -s standardFlowEnabled=false -s directAccessGrantsEnabled=false

# id клиента и его secret (secret запишите в .env, в чат не выводите)
CLIENT_ID=$(docker compose exec keycloak /opt/keycloak/bin/kcadm.sh get clients -r WebMarketplaceRealm \
  -q clientId=webstore-backend --fields id --format csv --noquotes | tail -n 1)
docker compose exec keycloak /opt/keycloak/bin/kcadm.sh get "clients/$CLIENT_ID/client-secret" \
  -r WebMarketplaceRealm

# назначить realm-роль сервисному аккаунту
docker compose exec keycloak /opt/keycloak/bin/kcadm.sh add-roles -r WebMarketplaceRealm \
  --uusername service-account-webstore-backend --rolename profile-spi-caller
```

## 3. Настроить бэкенд

В `.env`:

```ini
KEYCLOAK_BASE_URL=http://keycloak:8080          # внутренний адрес, не публичный домен
KEYCLOAK_REALM=WebMarketplaceRealm
KEYCLOAK_CLIENT_ID=webstore-backend
KEYCLOAK_CLIENT_SECRET=<secret из Credentials>
KEYCLOAK_ISSUER=http://localhost:8080/realms/WebMarketplaceRealm
KEYCLOAK_METADATA_ADDRESS=http://keycloak:8080/realms/WebMarketplaceRealm/.well-known/openid-configuration
KEYCLOAK_AUDIENCE=account
```

`KEYCLOAK_ISSUER` и `KEYCLOAK_METADATA_ADDRESS` должны указывать на один и тот же realm:
issuer в токене всегда содержит публичный адрес, metadata может идти по внутреннему.

## 4. Проверка

1. Получить токен сервисного аккаунта:

```bash
curl -s -X POST http://localhost:8080/realms/WebMarketplaceRealm/protocol/openid-connect/token \
  -d grant_type=client_credentials \
  -d client_id=webstore-backend \
  -d client_secret="$KEYCLOAK_CLIENT_SECRET"
```

2. Убедиться, что в `access_token` есть роль:

```bash
# раскодировать payload (средняя часть токена) и найти profile-spi-caller
```

3. Вызвать SPI этим токеном:

```bash
curl -i -X POST http://localhost:8080/realms/WebMarketplaceRealm/phone-number/change-phone-number \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"userId":"<id>","newPhoneNumber":"+380501234567"}'
```

Ожидаемо: `200` при корректных данных, `400` при неверном формате, `409` при занятом номере.
Без токена или без роли — `401`.

## 5. Безопасность

- SPI-эндпоинты не публикуются наружу: в продакшене перед Keycloak стоит reverse proxy с
  белым списком путей, порт Keycloak наружу не открывается.
- Секрет клиента хранится только в `.env`/менеджере секретов; при подозрении на утечку —
  **Credentials → Regenerate** и обновить `.env`.
- Роль выдаётся только сервисному аккаунту бэкенда. Пользовательские клиенты
  (`angular-client`, `web-api`) её не получают.
