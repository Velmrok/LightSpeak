namespace Common.Identity.Keycloak;

public sealed class KeycloakOptions
{
    public string Authority { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;

    internal bool IsValid =>
        Uri.IsWellFormedUriString(Authority, UriKind.Absolute)
        && Authority.Contains("/realms/", StringComparison.Ordinal)
        && !string.IsNullOrWhiteSpace(ClientId)
        && !string.IsNullOrWhiteSpace(ClientSecret);

    internal Uri RealmUri => new(Authority.TrimEnd('/') + "/");

    internal Uri AdminRealmUri
    {
        get
        {
            var authority = Authority.TrimEnd('/');
            var realmsIndex = authority.LastIndexOf("/realms/", StringComparison.Ordinal);
            return new Uri($"{authority[..realmsIndex]}/admin{authority[realmsIndex..]}/");
        }
    }
}
