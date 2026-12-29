using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheTrace.Business.Volunteers;

namespace TheTrace.Presentation.Controllers.Volunteers;

[ApiController]
[Authorize]
[Route("api")]
public sealed class InvitationsController : ControllerBase
{
    private readonly IMobilizationService _mobilization;
    public InvitationsController(IMobilizationService mobilization) => _mobilization = mobilization;

    [Authorize(Policy = "Volunteer")]
    [HttpGet("invitations/mine")]
    public async Task<ActionResult<IReadOnlyList<InvitationDto>>> Mine(CancellationToken ct) =>
        Ok(await _mobilization.ListForVolunteerAsync(User.ToActor(), ct));

    [Authorize(Policy = "Volunteer")]
    [HttpPost("invitations/{id:int}/respond")]
    public async Task<ActionResult<InvitationDto>> Respond(int id, RespondRequest request, CancellationToken ct) =>
        Ok(await _mobilization.RespondAsync(id, request.Accept, User.ToActor(), ct));

    [Authorize(Policy = "Staff")]
    [HttpGet("cases/{caseId:int}/invitations")]
    public async Task<ActionResult<IReadOnlyList<CaseInvitationDto>>> ForCase(int caseId, CancellationToken ct) =>
        Ok(await _mobilization.ListForCaseAsync(caseId, User.ToActor(), ct));

    [Authorize(Policy = "Staff")]
    [HttpPost("cases/{caseId:int}/invitations/auto")]
    public async Task<ActionResult<IReadOnlyList<CaseInvitationDto>>> Auto(int caseId, CancellationToken ct) =>
        Ok(await _mobilization.CreateInvitationsForCaseAsync(caseId, User.ToActor(), ct));

    [Authorize(Policy = "Staff")]
    [HttpPost("cases/{caseId:int}/invitations")]
    public async Task<ActionResult<CaseInvitationDto>> Manual(int caseId, ManualInviteRequest request, CancellationToken ct) =>
        Ok(await _mobilization.InviteManuallyAsync(caseId, request.VolunteerId, User.ToActor(), ct));

    [Authorize(Policy = "Staff")]
    [HttpPost("invitations/{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        await _mobilization.CancelAsync(id, User.ToActor(), ct);
        return NoContent();
    }
}
