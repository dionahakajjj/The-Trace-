using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheTrace.Business.Shared;
using TheTrace.Business.Volunteers;

namespace TheTrace.Presentation.Controllers.Volunteers;

[ApiController]
[Authorize]
[Route("api/volunteers")]
public sealed class VolunteersController : ControllerBase
{
    private readonly IVolunteerProfileService _profiles;
    public VolunteersController(IVolunteerProfileService profiles) => _profiles = profiles;

    [Authorize(Policy = "Staff")]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VolunteerSummaryDto>>> List(CancellationToken ct) =>
        Ok(await _profiles.ListAsync(User.ToActor(), ct));

    [Authorize(Policy = "Volunteer")]
    [HttpGet("me")]
    public async Task<ActionResult<VolunteerProfileDto>> Me(CancellationToken ct) =>
        Ok(await _profiles.GetMeAsync(User.ToActor(), ct));

    [Authorize(Policy = "Volunteer")]
    [HttpPut("me")]
    public async Task<ActionResult<VolunteerProfileDto>> UpdateProfile(UpdateProfileRequest request, CancellationToken ct) =>
        Ok(await _profiles.UpdateProfileAsync(request, User.ToActor(), ct));

    [Authorize(Policy = "Volunteer")]
    [HttpPut("me/skills")]
    public async Task<ActionResult<VolunteerProfileDto>> SetSkills(SetSkillsRequest request, CancellationToken ct) =>
        Ok(await _profiles.SetSkillsAsync(request.SkillIds, User.ToActor(), ct));

    [Authorize(Policy = "Volunteer")]
    [HttpPost("me/certifications")]
    public async Task<ActionResult<VolunteerProfileDto>> AddCertification(CertificationRequest request, CancellationToken ct) =>
        Ok(await _profiles.AddCertificationAsync(request, User.ToActor(), ct));

    [Authorize(Policy = "Volunteer")]
    [HttpDelete("me/certifications/{id:int}")]
    public async Task<ActionResult<VolunteerProfileDto>> RemoveCertification(int id, CancellationToken ct) =>
        Ok(await _profiles.RemoveCertificationAsync(id, User.ToActor(), ct));

    [Authorize(Policy = "Volunteer")]
    [HttpPut("me/availability")]
    public async Task<ActionResult<VolunteerProfileDto>> SetAvailability(SetAvailabilityRequest request, CancellationToken ct) =>
        Ok(await _profiles.SetAvailabilityAsync(request.Availability, User.ToActor(), ct));

    [Authorize(Policy = "Staff")]
    [HttpPost("{id:int}/account-status")]
    public async Task<ActionResult<VolunteerSummaryDto>> SetAccountStatus(int id, AccountStatusRequest request, CancellationToken ct) =>
        Ok(await _profiles.SetAccountStatusAsync(id, request.Status, request.Reason, User.ToActor(), ct));
}

public sealed record AccountStatusRequest(string Status, string? Reason);
