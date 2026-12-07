package com.webmarketplace.email;

import org.keycloak.models.KeycloakSession;
import org.keycloak.models.KeycloakSessionFactory;
import org.keycloak.services.resource.RealmResourceProvider;
import org.keycloak.services.resource.RealmResourceProviderFactory;
import org.keycloak.Config.Scope;

public class EmailResourceProviderFactory implements RealmResourceProviderFactory{

    @Override
    public String getId()
    {
        return "email";
    }
    
    @Override 
    public void init(Scope confing){}

    @Override 
    public void postInit(KeycloakSessionFactory factory) {}

    @Override 
    public void close() {}

    @Override
    public RealmResourceProvider create(KeycloakSession session) {
        return new EmailResourceProvider(session);
    }
}


