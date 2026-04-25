using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Infrastructure.Services;

/// <summary>Reads the caller's identity from the current <see cref="HttpContext"/>.</summary>
public sealed class HttpContextCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    /// <summary>Initializes the service with an HTTP context accessor.</summary>
    public HttpContextCurrentUser(IHttpContextAccessor accessor)
    {
        ArgumentNullException.ThrowIfNull(accessor);
        _accessor = accessor;
    }

    /// <summary>Gets the authenticated user's identifier from the JWT <c>sub</c> claim.</summary>
    public Guid UserId
    {
        get
        {
            var user = _accessor.HttpContext?.User;
            if (user == null)
                return Guid.Empty;
            
            var subClaim = user.FindFirst(ClaimTypes.NameIdentifier);
            if (subClaim != null && Guid.TryParse(subClaim.Value, out var id))
                return id;
            
            subClaim = user.FindFirst(JwtRegisteredClaimNames.Sub);
            if (subClaim != null && Guid.TryParse(subClaim.Value, out var subId))
                return subId;
            
            return Guid.Empty;
        }
    }

    /// <summary>Gets a value indicating whether the current request is authenticated.</summary>
    public bool IsAuthenticated =>
        _accessor.HttpContext?.User.Identity?.IsAuthenticated == true;
}
