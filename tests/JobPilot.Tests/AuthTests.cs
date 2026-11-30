using System.Net;
using System.Net.Http.Json;
using JobPilot.Tests.Infrastructure;

namespace JobPilot.Tests;

public sealed class AuthTests(JobPilotFactory factory) : IClassFixture<JobPilotFactory>
{
    [PostgresFact]
    public async Task Protected_endpoint_without_login_returns_401_instead_of_redirect()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/auth/manage/info");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [PostgresFact]
    public async Task Register_login_with_cookie_then_logout()
    {
        var client = factory.CreateClient();
        var credentials = new { email = $"user-{Guid.NewGuid():N}@example.com", password = "Passw0rd!" };

        (await client.PostAsJsonAsync("/api/auth/register", credentials)).EnsureSuccessStatusCode();
        (await client.PostAsJsonAsync("/api/auth/login?useCookies=true", credentials)).EnsureSuccessStatusCode();

        var info = await client.GetFromJsonAsync<UserInfo>("/api/auth/manage/info");
        Assert.Equal(credentials.email, info!.Email);

        (await client.PostAsync("/api/auth/logout", content: null)).EnsureSuccessStatusCode();
        var afterLogout = await client.GetAsync("/api/auth/manage/info");
        Assert.Equal(HttpStatusCode.Unauthorized, afterLogout.StatusCode);
    }

    private sealed record UserInfo(string Email);
}
