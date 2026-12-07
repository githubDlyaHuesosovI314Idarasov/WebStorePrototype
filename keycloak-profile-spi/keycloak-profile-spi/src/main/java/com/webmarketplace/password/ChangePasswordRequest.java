package com.webmarketplace.password;

public record ChangePasswordRequest(
    String userId,
    String newPassword,
    String sessionId
) {}