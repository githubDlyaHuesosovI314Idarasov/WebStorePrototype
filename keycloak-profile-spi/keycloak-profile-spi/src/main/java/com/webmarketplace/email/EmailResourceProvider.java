package com.webmarketplace.email;

import jakarta.ws.rs.Consumes;
import jakarta.ws.rs.POST;
import jakarta.ws.rs.Path;
import jakarta.ws.rs.Produces;
import jakarta.ws.rs.core.MediaType;
import jakarta.ws.rs.core.Response;

import java.util.Locale;

import org.keycloak.common.ClientConnection;
import org.keycloak.events.Details;
import org.keycloak.events.Errors;
import org.keycloak.events.EventBuilder;
import org.keycloak.events.EventType;
import org.keycloak.models.KeycloakSession;
import org.keycloak.models.ModelException;
import org.keycloak.models.RealmModel;
import org.keycloak.models.UserModel;
import org.keycloak.services.resource.RealmResourceProvider;
import org.keycloak.services.validation.Validation;

import com.webmarketplace.common.ServiceCaller;
import com.webmarketplace.common.SpiErrorResponse;

@Path("/")
@Consumes(MediaType.APPLICATION_JSON)
@Produces(MediaType.APPLICATION_JSON)
public class EmailResourceProvider implements RealmResourceProvider {

    private final KeycloakSession session;
    private static final int MAX_EMAIL_LENGTH = 254;

    public EmailResourceProvider(KeycloakSession session) {
        this.session = session;
    }

    @POST
    @Path("change-email")
    public Response changeEmail(ChangeEmailRequest request) {

        if (!ServiceCaller.isAuthorized(session)) {
            return error(Response.Status.UNAUTHORIZED, "UNAUTHORIZED", "Unauthorized.");
        }
        if (isBadRequest(request)) {
            return error(Response.Status.BAD_REQUEST, "INVALID_REQUEST", "Invalid request.");
        }

        RealmModel realm = session.getContext().getRealm();
        ClientConnection connection = session.getContext().getConnection();
        UserModel user = session.users().getUserById(realm, request.userId());
        if (user == null || !user.isEnabled()) {
            return error(Response.Status.NOT_FOUND, "USER_UNAVAILABLE", "User not found or not available.");
        }

        String currentEmail = user.getEmail();
        String newEmail = request.newEmail().trim().toLowerCase(Locale.ROOT);
        EventBuilder event = new EventBuilder(realm, session, connection)
                .event(EventType.UPDATE_EMAIL)
                .user(user)
                .detail(Details.PREVIOUS_EMAIL, currentEmail)
                .detail(Details.UPDATED_EMAIL, newEmail)
                .detail("source", "internal-api");

        if (newEmail.length() > MAX_EMAIL_LENGTH || !Validation.isEmailValid(newEmail)) {
            event.error(Errors.INVALID_EMAIL);
            return error(Response.Status.BAD_REQUEST, "INVALID_EMAIL", "Invalid email address.");
        }
        if (newEmail.equalsIgnoreCase(currentEmail)) {
            event.error(Errors.INVALID_EMAIL);
            return error(Response.Status.BAD_REQUEST, "SAME_EMAIL", "New email must differ from the current one.");
        }

        if (!realm.isDuplicateEmailsAllowed()) {
            UserModel existing = session.users().getUserByEmail(realm, newEmail);
            if (existing != null && !existing.getId().equals(user.getId())) {
                event.error(Errors.EMAIL_IN_USE);
                return error(Response.Status.CONFLICT, "EMAIL_IN_USE", "Email is already in use.");
            }
        }
        // With "email as username" the address is also the login name, so it must be unique
        // even when the realm allows duplicate email addresses.
        if (realm.isRegistrationEmailAsUsername()) {
            UserModel usernameOwner = session.users().getUserByUsername(realm, newEmail);
            if (usernameOwner != null && !usernameOwner.getId().equals(user.getId())) {
                event.error(Errors.EMAIL_IN_USE);
                return error(Response.Status.CONFLICT, "EMAIL_IN_USE", "Email is already in use.");
            }
        }

        try {
            if (realm.isRegistrationEmailAsUsername()) {
                user.setUsername(newEmail);
            }
            user.setEmail(newEmail);
            user.setEmailVerified(true);
        } catch (ModelException e) {
            // A failed username update must not leave the account half-changed.
            session.getTransactionManager().setRollbackOnly();
            event.error(Errors.EMAIL_IN_USE);
            return error(Response.Status.CONFLICT, "EMAIL_IN_USE", "Email is already in use.");
        }

        event.success();
        return Response.noContent().build();
    }

    private boolean isBadRequest(ChangeEmailRequest request) {
        return request == null || isBlank(request.userId()) || isBlank(request.newEmail());
    }

    private static boolean isBlank(String s) {
        return s == null || s.isBlank();
    }

    private Response error(Response.Status status, String code, String message) {
        return Response.status(status).entity(new SpiErrorResponse(code, message)).build();
    }

    @Override
    public Object getResource() {
        return this;
    }

    @Override
    public void close() {
        // Nothing to close.
    }
}
