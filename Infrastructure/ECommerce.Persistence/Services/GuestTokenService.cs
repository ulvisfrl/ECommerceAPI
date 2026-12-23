using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;

namespace ECommerce.Persistence.Services;

public class GuestTokenService : IGuestTokenService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    private const string CookieName = "GuestToken";

    public GuestTokenService(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid GetOrCreateToken()
    {
        var context = _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException(
                "HTTP context is unavailable.");

        if (context.Request.Cookies.TryGetValue(
                CookieName, out var tokenValue) &&
            Guid.TryParse(tokenValue, out var existingToken) &&
            existingToken != Guid.Empty)
        {
            return existingToken;
        }

        var newToken = Guid.NewGuid();

        context.Response.Cookies.Append(
            CookieName,
            newToken.ToString(),
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                IsEssential = true
            });

        return newToken;
    }
}