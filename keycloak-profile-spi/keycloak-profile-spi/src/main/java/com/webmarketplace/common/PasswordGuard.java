package com.webmarketplace.common;

import java.util.Set;

import org.keycloak.common.ClientConnection;
import org.keycloak.models.KeycloakSession;
import org.keycloak.models.RealmModel;
import org.keycloak.models.UserCredentialModel;
import org.keycloak.models.UserModel;
import org.keycloak.services.managers.BruteForceProtector;

public final class PasswordGuard {
    
    public enum Result { OK, LOCKED, INVALID }
    private static final Set<String> CATEGORIES = Set.of();

    private PasswordGuard() {}

    public static Result check(KeycloakSession session, RealmModel realm, UserModel user, String password, ClientConnection connection){
        BruteForceProtector bf = session.getProvider(BruteForceProtector.class);
        if(bf.isTemporarilyDisabled(session, realm, user)){
            return Result.LOCKED;
        }
        if(!user.credentialManager().isValid(UserCredentialModel.password(password))){
            bf.failedLogin(realm, user, connection, session.getContext().getUri(), CATEGORIES);
            return Result.INVALID;
        }
        return Result.OK;
    }

}
