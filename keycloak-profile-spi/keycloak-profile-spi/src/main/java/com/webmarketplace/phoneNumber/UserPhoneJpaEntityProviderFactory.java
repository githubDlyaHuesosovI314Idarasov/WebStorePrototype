package com.webmarketplace.phoneNumber;

import org.keycloak.Config;
import org.keycloak.connections.jpa.entityprovider.JpaEntityProviderFactory;
import org.keycloak.models.KeycloakSession;
import org.keycloak.models.KeycloakSessionFactory;

public class UserPhoneJpaEntityProviderFactory implements JpaEntityProviderFactory {

    public static final String ID = "user-phone-jpa";

    @Override
    public UserPhoneJpaEntityProvider create(KeycloakSession session) {
        return new UserPhoneJpaEntityProvider();
    }

    @Override
    public void init(Config.Scope config) {
        // No configuration.
    }

    @Override
    public void postInit(KeycloakSessionFactory factory) {
        // No post-initialization.
    }

    @Override
    public void close() {
        // Nothing to close.
    }

    @Override
    public String getId() {
        return ID;
    }
}
