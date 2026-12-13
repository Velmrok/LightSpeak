namespace Common.Dto;

public abstract record KeycloakAdminUserEvent(long Time, string ResourcePath, string? Representation)
{
    public string? UserId => ResourcePath.Split('/') is ["users", var id] ? id : null;
}

public record KeycloakAdminUpdateUserEvent(long Time, string ResourcePath, string? Representation)
    : KeycloakAdminUserEvent(Time, ResourcePath, Representation);

public record KeycloakAdminDeleteUserEvent(long Time, string ResourcePath, string? Representation)
    : KeycloakAdminUserEvent(Time, ResourcePath, Representation);
