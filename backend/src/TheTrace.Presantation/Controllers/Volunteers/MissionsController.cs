using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheTrace.Business.Cases;
using TheTrace.Business.Volunteers;

namespace TheTrace.Presentation.Controllers.Volunteers;

[ApiController]
[Authorize]
[Route("api/missions")]
public sealed class MissionsController : ControllerBase
{
    private readonly IMissionService _missions;
    public MissionsController(IMissionService missions) => _missions = missions;

    [Authorize(Policy = "Volunteer")]
    [HttpGet("mine")]
    public async Task<ActionResult<IReadOnlyList<MissionSummaryDto>>> Mine(CancellationToken ct) =>
        Ok(await _missions.ListMyMissionsAsync(User.ToActor(), ct));

    [Authorize(Policy = "Volunteer")]
    [HttpGet("{caseId:int}")]
    public async Task<ActionResult<CaseMissionDto>> Get(int caseId, CancellationToken ct) =>
        Ok(await _missions.GetMissionAsync(caseId, User.ToActor(), ct));

    [Authorize(Policy = "Volunteer")]
    [HttpPost("{caseId:int}/location")]
    public async Task<IActionResult> UpdateLocation(int caseId, LocationRequest request, CancellationToken ct)
    {
        await _missions.UpdateLocationAsync(caseId, request.Latitude, request.Longitude, User.ToActor(), ct);
        return NoContent();
    }

    [Authorize(Policy = "Staff")]
    [HttpGet("{caseId:int}/team")]
    public async Task<ActionResult<IReadOnlyList<TeamMemberDto>>> Team(int caseId, CancellationToken ct) =>
        Ok(await _missions.ListTeamAsync(caseId, User.ToActor(), ct));
}
