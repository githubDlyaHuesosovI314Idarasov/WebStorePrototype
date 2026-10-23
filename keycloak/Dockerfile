FROM quay.io/keycloak/keycloak:26.7 AS builder
COPY keycloak-2fa-sms-authenticator-main/target/dasniko.keycloak-2fa-sms-authenticator.jar /opt/keycloak/providers/
RUN /opt/keycloak/bin/kc.sh build

FROM quay.io/keycloak/keycloak:26.7
COPY --from=builder /opt/keycloak/ /opt/keycloak/