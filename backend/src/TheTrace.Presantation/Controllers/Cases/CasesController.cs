using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheTrace.Business.Cases;
using TheTrace.Business.Shared;

namespace TheTrace.Presentation.Controllers.Cases;

// Moduli A · Rastet dhe Operacionet (Diona Hakaj) · pika hyrëse e stafit
[ApiController]
[Authorize(Policy = "Staff")]
[Route("api/cases")]
public sealed class CasesController : ControllerBase
{
    private readonly ICaseOperationsFacade _cases;
    public CasesController(ICaseOperationsFacade cases) => _cases = cases;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CaseSummaryDto>>> List([FromQuery] string? status, CancellationToken ct) =>
        Ok(await _cases.ListAsync(status, User.ToActor(), ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CaseDetailDto>> Detail(int id, CancellationToken ct) =>
        Ok(await _cases.GetDetailAsync(id, User.ToActor(), ct));

    [HttpPost("{id:int}/verify")]
    public async Task<ActionResult<CaseSummaryDto>> Verify(int id, CancellationToken ct) =>
        Ok(await _cases.VerifyAsync(id, User.ToActor(), ct));

    [HttpPost("{id:int}/reject")]
    public async Task<ActionResult<CaseSummaryDto>> Reject(int id, ReasonRequest request, CancellationToken ct) =>
        Ok(await _cases.RejectAsync(id, request.Reason, User.ToActor(), ct));

    [HttpPost("{id:int}/activate")]
    public async Task<ActionResult<CaseSummaryDto>> Activate(int id, CancellationToken ct) =>
        Ok(await _cases.ActivateAsync(id, User.ToActor(), ct));

    [HttpPost("{id:int}/suspend")]
    public async Task<ActionResult<CaseSummaryDto>> Suspend(int id, ReasonRequest request, CancellationToken ct) =>
        Ok(await _cases.SuspendAsync(id, request.Reason, User.ToActor(), ct));

    [HttpPost("{id:int}/close")]
    public async Task<ActionResult<CaseSummaryDto>> Close(int id, NoteRequest request, CancellationToken ct) =>
        Ok(await _cases.CloseAsync(id, request.Note, User.ToActor(), ct));

    [HttpPost("{id:int}/publish")]
    public async Task<ActionResult<PublicCaseDto>> Publish(int id, SummaryRequest request, CancellationToken ct) =>
        Ok(await _cases.PublishAsync(id, request.Summary, User.ToActor(), ct));

    [HttpPost("{id:int}/unpublish")]
    public async Task<IActionResult> Unpublish(int id, CancellationToken ct)
    {
        await _cases.UnpublishAsync(id, User.ToActor(), ct);
        return NoContent();
    }

    [HttpPost("{id:int}/areas")]
    public async Task<ActionResult<SearchAreaDto>> AddArea(int id, AreaRequest request, CancellationToken ct) =>
        Ok(await _cases.AddAreaAsync(id, request, User.ToActor(), ct));

    [HttpPost("areas/{areaId:int}/status")]
    public async Task<ActionResult<SearchAreaDto>> SetAreaStatus(int areaId, StatusRequest request, CancellationToken ct) =>
        Ok(await _cases.SetAreaStatusAsync(areaId, request.Status, User.ToActor(), ct));

    [HttpPost("{id:int}/notes")]
    public async Task<ActionResult<LogEntryDto>> AddNote(int id, MessageRequest request, CancellationToken ct) =>
        Ok(await _cases.AddNoteAsync(id, request.Message, User.ToActor(), ct));
}
