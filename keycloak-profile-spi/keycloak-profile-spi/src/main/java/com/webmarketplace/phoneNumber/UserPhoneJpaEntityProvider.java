package com.webmarketplace.phoneNumber;

import java.util.Collections;
import java.util.List;

import org.keycloak.connections.jpa.entityprovider.JpaEntityProvider;

public class UserPhoneJpaEntityProvider implements JpaEntityProvider {

    @Override
    public List<Class<?>> getEntities() {
        return Collections.singletonList(UserPhoneEntity.class);
    }

    @Override
    public String getChangelogLocation() {
        return "META-INF/jpa-changelog-user-phone.xml";
    }

    @Override
    public String getFactoryId() {
        return UserPhoneJpaEntityProviderFactory.ID;
    }

    @Override
    public void close() {
        // Nothing to close.
    }
}
