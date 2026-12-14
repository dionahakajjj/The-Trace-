using System.Security.Claims;
using TheTrace.Business.Shared;

namespace TheTrace.Presentation.Controllers;

public static class ActorExtensions
{
    /// <summary>Ndërton ActorContext nga claims e JWT-së (kontrollerët nuk kalojnë kurrë ClaimsPrincipal te biznesi).</summary>
    public static ActorContext ToActor(this ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
        var role = user.FindFirstValue(ClaimTypes.Role);
        if (!int.TryParse(id, out var userId) || string.IsNullOrEmpty(role))
        {
            throw new AuthenticationFailedException("Sesioni i pavlefshëm.");
        }
        return new ActorContext(userId, user.FindFirstValue(ClaimTypes.Name) ?? "", role);
    }
}
