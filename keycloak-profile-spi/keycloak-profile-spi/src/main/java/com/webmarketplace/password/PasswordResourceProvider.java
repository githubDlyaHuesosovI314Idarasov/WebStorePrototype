package com.webmarketplace.password;


import jakarta.ws.rs.Consumes;
import jakarta.ws.rs.POST;
import jakarta.ws.rs.Path;
import jakarta.ws.rs.Produces;
import jakarta.ws.rs.core.MediaType;
import jakarta.ws.rs.core.Response;

import java.util.Set;
import java.util.stream.Collectors;

import org.keycloak.common.ClientConnection;
import org.keycloak.events.Details;
import org.keycloak.events.Errors;
import org.keycloak.events.EventBuilder;
import org.keycloak.events.EventType;
import org.keycloak.models.KeycloakSession;
import org.keycloak.models.ModelException;
import org.keycloak.models.RealmModel;
import org.keycloak.models.UserModel;
import org.keycloak.models.credential.PasswordCredentialModel;
import org.keycloak.models.UserCredentialModel;
import org.keycloak.services.managers.BruteForceProtector;
import org.keycloak.services.resource.RealmResourceProvider;

import com.webmarketplace.common.PasswordGuard;
import com.webmarketplace.common.ServiceCaller;
import com.webmarketplace.common.SpiErrorResponse;


@Path("/")
@Consumes(MediaType.APPLICATION_JSON)
@Produces(MediaType.APPLICATION_JSON)
public class PasswordResourceProvider implements RealmResourceProvider {

    private final KeycloakSession session;
    public PasswordResourceProvider(KeycloakSession session) {
        this.session = session;
    }

    @POST
    @Path("change-password")
    public Response changePassword(ChangePasswordRequest request) {

        if (!ServiceCaller.isAuthorized(session)) {
            return Response.status(Response.Status.UNAUTHORIZED).build();
        }
        if (isBadRequest(request)) {
            return error(Response.Status.BAD_REQUEST,"INVALID_REQUEST","Invalid request.");
        }

        RealmModel realm = session.getContext().getRealm();
        ClientConnection connection = session.getContext().getConnection();
        UserModel user = session.users().getUserById(realm, request.userId());
        if (user == null || !user.isEnabled()) {
            return error(Response.Status.NOT_FOUND,"USER_UNAVAILABLE","User not found or not available.");
        }

        EventBuilder event = new EventBuilder(realm, session, connection).event(EventType.UPDATE_CREDENTIAL).user(user).detail(Details.CREDENTIAL_TYPE, PasswordCredentialModel.TYPE).detail("source", "internal-api");
        
        var credentials = user.credentialManager();
        if(credentials.isValid(UserCredentialModel.password(request.newPassword()))){
            event.error(Errors.PASSWORD_REJECTED);
            return error(Response.Status.BAD_REQUEST, "SAME_PASSWORD", "New password must differ from the current one.");
        }

        try{
            credentials.updateCredential(UserCredentialModel.password(request.newPassword()));
        }
        catch(ModelException e){
            event.error(Errors.PASSWORD_REJECTED);
            return error(Response.Status.BAD_REQUEST, "PASSWORD_POLICY_VIOLATION", "Password does not meet the policy requirements.");
        }

        String keepSid = request.sessionId();

        session.sessions().getUserSessionsStream(realm, user)
            .filter(s -> !isBlank(keepSid) || !s.getId().equals(keepSid))
            .collect(Collectors.toList())
            .forEach(s -> session.sessions().removeUserSession(realm, s));
        event.success();
        return Response.noContent().build();
    }

    private boolean isBadRequest(ChangePasswordRequest request){
        if(request == null || isBlank(request.userId()) || isBlank(request.newPassword())){
            return true;
        }
        return false;
    }

    private static boolean isBlank(String s){
        return s == null || s.isBlank();
    }

    private Response error(Response.Status status, String code, String message){
        return Response.status(status).entity(new SpiErrorResponse(code, message)).build();
    }

    @Override
    public Object getResource() {
        return this;
    }

    @Override
    public void close() {}
}