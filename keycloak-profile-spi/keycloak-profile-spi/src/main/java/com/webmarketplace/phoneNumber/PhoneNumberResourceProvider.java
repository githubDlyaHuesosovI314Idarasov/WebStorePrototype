package com.webmarketplace.phoneNumber;

import java.util.Objects;
import java.util.regex.Pattern;

import org.keycloak.common.ClientConnection;
import org.keycloak.events.Errors;
import org.keycloak.events.EventBuilder;
import org.keycloak.events.EventType;
import org.keycloak.models.KeycloakSession;
import org.keycloak.models.ModelException;
import org.keycloak.models.RealmModel;
import org.keycloak.models.UserModel;
import org.keycloak.services.managers.BruteForceProtector;
import org.keycloak.services.resource.RealmResourceProvider;

import com.webmarketplace.common.ServiceCaller;
import com.webmarketplace.common.SpiErrorResponse;

import jakarta.ws.rs.Consumes;
import jakarta.ws.rs.POST;
import jakarta.ws.rs.Path;
import jakarta.ws.rs.Produces;
import jakarta.ws.rs.core.MediaType;
import jakarta.ws.rs.core.Response;

@Path("/")
@Consumes(MediaType.APPLICATION_JSON)
@Produces(MediaType.APPLICATION_JSON)
public class PhoneNumberResourceProvider implements RealmResourceProvider{

    private final KeycloakSession session;
    private static final Pattern E164 = Pattern.compile("^\\+[1-9]\\d{6,14}$");
    private static final String PHONE_ATTR = "phoneNumber";
    private static final String PHONE_VERIFIED_ATTR = "phoneNumberVerified";

    public PhoneNumberResourceProvider(KeycloakSession session) {
        this.session = session;
    }

    @POST
    @Path("change-phone-number")
    public Response changePhoneNumber(ChangePhoneRequest request){

        if(!ServiceCaller.isAuthorized(session)){
            return Response.status(Response.Status.UNAUTHORIZED).build();
        }
        if(isBadRequest(request)){
            return error(Response.Status.BAD_REQUEST, "INVALID_REQUEST", "Invalid request.");
        }


        RealmModel realm = session.getContext().getRealm();
        ClientConnection connection = session.getContext().getConnection();
        UserModel user = session.users().getUserById(realm, request.userId());

        String currentPhoneNumber = user.getFirstAttribute("phoneNumber");
        String newPhone = request.newPhoneNumber().trim();

        EventBuilder event = new EventBuilder(realm, session, connection).event(EventType.UPDATE_PROFILE).user(user).detail("previous_phone_number", currentPhoneNumber).detail("updated_phone_number",newPhone).detail("source", "internal-api");

        if (user == null || !user.isEnabled()) {
            return error(Response.Status.NOT_FOUND, "USER_UNAVAILABLE","User not found or not available.");
        }

        if(!E164.matcher(newPhone).matches()){
            event.error(Errors.INVALID_INPUT);
            return error(Response.Status.BAD_REQUEST, "INVALID_PHONE_NUMBER", "Invalid phone number.");
        }
        if(newPhone.equals(currentPhoneNumber)){
            event.error(Errors.INVALID_INPUT);
            return error(Response.Status.BAD_REQUEST, "SAME_PHONE_NUMBER", "New phone number must differ from the current one.");
        }

        boolean taken = session.users().searchForUserByUserAttributeStream(realm, PHONE_ATTR, newPhone).anyMatch(u -> !u.getId().equals(user.getId()));
        if(taken) {
            event.error(Errors.INVALID_INPUT);
            return error(Response.Status.CONFLICT, "PHONE_NUMBER_IN_USE", "Phone number is already in use");
        }

        user.setSingleAttribute(PHONE_ATTR, newPhone);
        user.setSingleAttribute(PHONE_VERIFIED_ATTR, "true");

        event.success();
        return Response.noContent().build();
    }

    private boolean isBadRequest(ChangePhoneRequest request){
        if(request == null || isBlank(request.userId()) || isBlank(request.newPhoneNumber())){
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
    public Object getResource() { return this; }

    @Override
    public void close() {}

}
