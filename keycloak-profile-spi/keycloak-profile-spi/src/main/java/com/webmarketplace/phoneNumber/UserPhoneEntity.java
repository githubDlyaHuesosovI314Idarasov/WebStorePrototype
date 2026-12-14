package com.webmarketplace.phoneNumber;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * Mirror of the user's verified phone number, kept only to enforce uniqueness at the
 * database level. The Keycloak user attribute {@code phoneNumber} remains the source of truth.
 */
@Entity
@Table(name = "USER_PHONE")
public class UserPhoneEntity {

    @Id
    @Column(name = "USER_ID", length = 36, nullable = false)
    private String userId;

    @Column(name = "REALM_ID", length = 255, nullable = false)
    private String realmId;

    @Column(name = "PHONE_NUMBER", length = 16, nullable = false)
    private String phoneNumber;

    public UserPhoneEntity() {
    }

    public UserPhoneEntity(String userId, String realmId, String phoneNumber) {
        this.userId = userId;
        this.realmId = realmId;
        this.phoneNumber = phoneNumber;
    }

    public String getUserId() {
        return userId;
    }

    public void setPhoneNumber(String phoneNumber) {
        this.phoneNumber = phoneNumber;
    }
}
