using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheTrace.Business.Shared;

namespace TheTrace.Presentation.Controllers.Shared;

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/audit")]
public sealed class AuditController : ControllerBase
{
    private readonly IAuditQueryService _audit;
    public AuditController(IAuditQueryService audit) => _audit = audit;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AuditEntryDto>>> Recent([FromQuery] int count = 100, CancellationToken ct = default) =>
        Ok(await _audit.ListRecentAsync(User.ToActor(), Math.Clamp(count, 1, 500), ct));
}