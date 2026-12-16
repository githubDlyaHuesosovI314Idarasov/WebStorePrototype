package com.webmarketplace.common;

import org.keycloak.models.KeycloakSession;
import org.keycloak.services.managers.AppAuthManager;

public final class ServiceCaller {
    private static final String ROLE = "profile-spi-caller";
    private ServiceCaller() {}

    public static boolean isAuthorized(KeycloakSession session){
        var auth = new AppAuthManager.BearerTokenAuthenticator(session).authenticate();
        if(auth == null || auth.token() == null) return false;
        var access = auth.token().getRealmAccess();
        return access != null && access.isUserInRole(ROLE);
    }
}
