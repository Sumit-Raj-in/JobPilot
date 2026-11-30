using Microsoft.AspNetCore.Identity;

namespace JobPilot.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("/api/auth").WithTags("Auth");

        // Built into ASP.NET Core Identity: /register, /login, /refresh, /manage/info, ...
        // The React app calls /login?useCookies=true so the browser keeps an HttpOnly session cookie.
        auth.MapIdentityApi<IdentityUser>();

        auth.MapPost("/logout", async (SignInManager<IdentityUser> signInManager) =>
        {
            await signInManager.SignOutAsync();
            return TypedResults.NoContent();
        });
    }
}
