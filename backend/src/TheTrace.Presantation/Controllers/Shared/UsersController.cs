using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheTrace.Business.Shared;

namespace TheTrace.Presentation.Controllers.Shared;

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly IAuthService _auth;
    public UsersController(IAuthService auth) => _auth = auth;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> List(CancellationToken ct) =>
        Ok(await _auth.ListUsersAsync(User.ToActor(), ct));

    [HttpPost("coordinators")]
    public async Task<ActionResult<UserDto>> CreateCoordinator(CreateCoordinatorRequest request, CancellationToken ct) =>
        await _auth.CreateCoordinatorAsync(request, User.ToActor(), ct);

    [HttpPost("{id:int}/status")]
    public async Task<ActionResult<UserDto>> SetStatus(int id, StatusRequest request, CancellationToken ct) =>
        await _auth.SetStatusAsync(id, request.Status, User.ToActor(), ct);
}
