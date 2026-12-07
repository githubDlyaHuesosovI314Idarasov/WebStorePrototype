package com.webmarketplace.phoneNumber;

import org.keycloak.Config.Scope;
import org.keycloak.models.KeycloakSession;
import org.keycloak.models.KeycloakSessionFactory;
import org.keycloak.services.resource.RealmResourceProvider;
import org.keycloak.services.resource.RealmResourceProviderFactory;

public class PhoneNumberResourceProviderFactory implements RealmResourceProviderFactory {

    @Override
    public void close() {}

    @Override
    public RealmResourceProvider create(KeycloakSession session) {
        return new PhoneNumberResourceProvider(session);
    }

    @Override
    public String getId() {
        return  "phone-number";
    }

    @Override
    public void init(Scope config) {}

    @Override
    public void postInit(KeycloakSessionFactory arg0) {}
    
}
