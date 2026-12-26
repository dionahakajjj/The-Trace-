using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TheTrace.Business.Shared;

namespace TheTrace.Presentation.Controllers.Shared;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<ActionResult<LoginResultDto>> Login(LoginRequest request, CancellationToken ct) =>
        await _auth.LoginAsync(request, ct);

    [HttpPost("activate")]
    [EnableRateLimiting("login")]
    public async Task<ActionResult<ActivationResultDto>> Activate(ActivateRequest request, CancellationToken ct) =>
        await _auth.ActivateAsync(request, ct);

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me(CancellationToken ct) =>
        await _auth.GetMeAsync(User.ToActor().UserId, ct);
}
