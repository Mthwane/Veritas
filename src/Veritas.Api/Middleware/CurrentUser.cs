using System.Security.Claims;
using Veritas.Application.Common.Interfaces;


namespace Veritas.Api.Middleware;

public sealed class CurrentUser(IHttpContextAccessor accessor , IWebHostEnvironment env):ICurrentUser
{

    public const string DevUserId = "dev-user-001";
    public string? UserId {
        get
        {
            var userId = accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (UserId is not null )
            {
                return UserId;
            }
            if (env.IsDevelopment())
            {
                return DevUserId;
            }
            return null;
         }
    }
        
      
        
}
