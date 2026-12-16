package com.webmarketplace.phoneNumber;

import java.sql.SQLException;
import java.util.regex.Pattern;

import org.keycloak.common.ClientConnection;
import org.keycloak.connections.jpa.JpaConnectionProvider;
import org.keycloak.events.Errors;
import org.keycloak.events.EventBuilder;
import org.keycloak.events.EventType;
import org.keycloak.models.KeycloakSession;
import org.keycloak.models.RealmModel;
import org.keycloak.models.UserModel;
import org.keycloak.services.resource.RealmResourceProvider;

import com.webmarketplace.common.ServiceCaller;
import com.webmarketplace.common.SpiErrorResponse;

import jakarta.persistence.EntityManager;
import jakarta.persistence.PersistenceException;
import jakarta.ws.rs.Consumes;
import jakarta.ws.rs.POST;
import jakarta.ws.rs.Path;
import jakarta.ws.rs.Produces;
import jakarta.ws.rs.core.MediaType;
import jakarta.ws.rs.core.Response;

@Path("/")
@Consumes(MediaType.APPLICATION_JSON)
@Produces(MediaType.APPLICATION_JSON)
public class PhoneNumberResourceProvider implements RealmResourceProvider {

    private final KeycloakSession session;
    private static final Pattern E164 = Pattern.compile("^\\+[1-9]\\d{6,14}$");
    private static final String PHONE_ATTR = "phoneNumber";
    private static final String PHONE_VERIFIED_ATTR = "phoneNumberVerified";
    private static final String SELECT_BY_PHONE =
            "select p from UserPhoneEntity p where p.realmId = :realmId and p.phoneNumber = :phone";
    private static final String UNIQUE_VIOLATION_SQL_STATE = "23505";

    public PhoneNumberResourceProvider(KeycloakSession session) {
        this.session = session;
    }

    @POST
    @Path("change-phone-number")
    public Response changePhoneNumber(ChangePhoneRequest request) {

        if (!ServiceCaller.isAuthorized(session)) {
            return error(Response.Status.UNAUTHORIZED, "UNAUTHORIZED", "Unauthorized.");
        }
        if (isBadRequest(request)) {
            return error(Response.Status.BAD_REQUEST, "INVALID_REQUEST", "Invalid request.");
        }

        RealmModel realm = session.getContext().getRealm();
        UserModel user = session.users().getUserById(realm, request.userId());
        if (user == null || !user.isEnabled()) {
            return error(Response.Status.NOT_FOUND, "USER_UNAVAILABLE", "User not found or not available.");
        }

        ClientConnection connection = session.getContext().getConnection();
        String currentPhoneNumber = user.getFirstAttribute(PHONE_ATTR);
        String newPhone = request.newPhoneNumber().trim();

        EventBuilder event = new EventBuilder(realm, session, connection)
                .event(EventType.UPDATE_PROFILE)
                .user(user)
                .detail("source", "internal-api");

        if (!E164.matcher(newPhone).matches()) {
            event.error(Errors.INVALID_INPUT);
            return error(Response.Status.BAD_REQUEST, "INVALID_PHONE_NUMBER", "Invalid phone number.");
        }
        if (newPhone.equals(currentPhoneNumber)) {
            event.error(Errors.INVALID_INPUT);
            return error(Response.Status.BAD_REQUEST, "SAME_PHONE_NUMBER", "New phone number must differ from the current one.");
        }

        // Existing users keep their phone in the user attribute, so both sources are checked.
        boolean takenByAttribute = session.users()
                .searchForUserByUserAttributeStream(realm, PHONE_ATTR, newPhone)
                .anyMatch(u -> !u.getId().equals(user.getId()));
        if (takenByAttribute) {
            event.error(Errors.INVALID_INPUT);
            return error(Response.Status.CONFLICT, "PHONE_NUMBER_IN_USE", "Phone number is already in use.");
        }

        JpaConnectionProvider jpaConnectionProvider = session.getProvider(JpaConnectionProvider.class);
        if (jpaConnectionProvider == null) {
            return error(Response.Status.INTERNAL_SERVER_ERROR, "PHONE_CHANGE_FAILED", "Phone uniqueness storage is unavailable.");
        }

        EntityManager entityManager = jpaConnectionProvider.getEntityManager();
        if (isTakenInUserPhone(entityManager, realm.getId(), newPhone, user.getId())) {
            event.error(Errors.INVALID_INPUT);
            return error(Response.Status.CONFLICT, "PHONE_NUMBER_IN_USE", "Phone number is already in use.");
        }

        try {
            UserPhoneEntity row = entityManager.find(UserPhoneEntity.class, user.getId());
            if (row == null) {
                entityManager.persist(new UserPhoneEntity(user.getId(), realm.getId(), newPhone));
            } else {
                row.setPhoneNumber(newPhone);
            }

            user.setSingleAttribute(PHONE_ATTR, newPhone);
            user.setSingleAttribute(PHONE_VERIFIED_ATTR, "true");

            // Force the unique index check before reporting success. If another request wins
            // the race, the database constraint rejects this one.
            entityManager.flush();
        } catch (PersistenceException e) {
            session.getTransactionManager().setRollbackOnly();
            if (!isUniqueViolation(e)) {
                throw e;
            }
            event.error(Errors.INVALID_INPUT);
            return error(Response.Status.CONFLICT, "PHONE_NUMBER_IN_USE", "Phone number is already in use.");
        }

        event.success();
        return Response.noContent().build();
    }

    private static boolean isUniqueViolation(Throwable error) {
        for (Throwable cause = error; cause != null; cause = cause.getCause()) {
            if (cause instanceof SQLException sqlException
                    && UNIQUE_VIOLATION_SQL_STATE.equals(sqlException.getSQLState())) {
                return true;
            }
        }
        return false;
    }

    private boolean isTakenInUserPhone(EntityManager entityManager, String realmId, String phone, String userId) {
        return entityManager.createQuery(SELECT_BY_PHONE, UserPhoneEntity.class)
                .setParameter("realmId", realmId)
                .setParameter("phone", phone)
                .setMaxResults(1)
                .getResultStream()
                .anyMatch(existing -> !existing.getUserId().equals(userId));
    }

    private boolean isBadRequest(ChangePhoneRequest request) {
        return request == null || isBlank(request.userId()) || isBlank(request.newPhoneNumber());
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
