ARG KEYCLOAK_VERSION=26.7.0

FROM maven:3.9-eclipse-temurin-21 AS spi-build
ARG KEYCLOAK_VERSION
WORKDIR /build

COPY keycloak-profile-spi/keycloak-profile-spi/pom.xml .
RUN --mount=type=cache,target=/root/.m2 \
    mvn -B -q dependency:go-offline -Dkeycloak.version=${KEYCLOAK_VERSION}

COPY keycloak-profile-spi/keycloak-profile-spi/src ./src
RUN --mount=type=cache,target=/root/.m2 \
    mvn -B -q package -DskipTests -Dkeycloak.version=${KEYCLOAK_VERSION}

RUN jar tf target/keycloak-profile-spi-1.0-SNAPSHOT.jar \
    | grep -q 'META-INF/services/org.keycloak.services.resource.RealmResourceProviderFactory'
RUN jar tf target/keycloak-profile-spi-1.0-SNAPSHOT.jar \
    | grep -q 'META-INF/services/org.keycloak.connections.jpa.entityprovider.JpaEntityProviderFactory'
RUN jar tf target/keycloak-profile-spi-1.0-SNAPSHOT.jar \
    | grep -q 'META-INF/jpa-changelog-user-phone.xml'

FROM quay.io/keycloak/keycloak:${KEYCLOAK_VERSION} AS kc-build
ENV KC_DB=postgres
COPY keycloak-2fa-sms-authenticator-main/target/dasniko.keycloak-2fa-sms-authenticator.jar /opt/keycloak/providers/
COPY providers/keycloak-theme-for-kc-all-other-versions.jar /opt/keycloak/providers/
COPY --from=spi-build /build/target/keycloak-profile-spi-1.0-SNAPSHOT.jar /opt/keycloak/providers/
RUN /opt/keycloak/bin/kc.sh build 



FROM quay.io/keycloak/keycloak:${KEYCLOAK_VERSION}
ENV KC_DB=postgres
ENV KC_HEALTH_ENABLED=true
COPY --from=kc-build /opt/keycloak/ /opt/keycloak/