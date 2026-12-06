using System.Net.Http.Json;

namespace LightSpeak.Tests.src;

public class AuthClient(CookieContainer cookieContainer)
{
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);

    public void ResetCookies()
    {
        foreach (Cookie cookie in cookieContainer.GetAllCookies())
            cookie.Expired = true;
    }

    public async Task<HttpResponseMessage> LoginAsync(
        HttpClient browser,
        string user,
        string pass,
        CancellationToken ct = default,
        TimeSpan? timeout = null)
    {
        var response = await browser
            .PostAsJsonAsync("/api/login", new { username = user, password = pass }, ct)
            .WaitAsync(timeout ?? DefaultTimeout, ct);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(
                $"POST /api/login returned {(int)response.StatusCode} {response.ReasonPhrase}. Body: {body}");
        }

        return response;
    }
}