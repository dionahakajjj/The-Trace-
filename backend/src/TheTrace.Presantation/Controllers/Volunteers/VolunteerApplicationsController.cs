using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheTrace.Business.Shared;
using TheTrace.Business.Volunteers;

namespace TheTrace.Presentation.Controllers.Volunteers;

[ApiController]
[Authorize(Policy = "Staff")]
[Route("api/volunteer-applications")]
public sealed class VolunteerApplicationsController : ControllerBase
{
    private readonly IVolunteerApplicationService _applications;
    public VolunteerApplicationsController(IVolunteerApplicationService applications) => _applications = applications;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ApplicationDto>>> List([FromQuery] string? status, CancellationToken ct) =>
        Ok(await _applications.ListAsync(status, User.ToActor(), ct));

    [HttpPost("{id:int}/start-review")]
    public async Task<ActionResult<ApplicationDto>> StartReview(int id, CancellationToken ct) =>
        Ok(await _applications.StartReviewAsync(id, User.ToActor(), ct));

    [HttpPost("{id:int}/approve")]
    public async Task<ActionResult<ApplicationDto>> Approve(int id, NoteRequest? request, CancellationToken ct) =>
        Ok(await _applications.ApproveAsync(id, request?.Note, User.ToActor(), ct));

    [HttpPost("{id:int}/reject")]
    public async Task<ActionResult<ApplicationDto>> Reject(int id, ReasonRequest request, CancellationToken ct) =>
        Ok(await _applications.RejectAsync(id, request.Reason, User.ToActor(), ct));
}
