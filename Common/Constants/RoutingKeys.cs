namespace Common.Constants;

public static class RoutingKeys
{
    public const string UserRegistered = "KK.EVENT.CLIENT.*.SUCCESS.*.REGISTER";
    public const string UserCreatedByAdmin = "KK.EVENT.ADMIN.*.SUCCESS.USER.CREATE";
    public const string UserUpdatedByAdmin = "KK.EVENT.ADMIN.*.SUCCESS.USER.UPDATE";
public const string UserDeletedByAdmin = "KK.EVENT.ADMIN.*.SUCCESS.USER.DELETE";
}