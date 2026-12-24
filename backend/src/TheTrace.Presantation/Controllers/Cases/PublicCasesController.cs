using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TheTrace.Business.Cases;

namespace TheTrace.Presentation.Controllers.Cases;

// Moduli A · Rastet dhe Operacionet (Diona Hakaj) · pika hyrëse publike
[ApiController]
[Route("api/public/cases")]
public sealed class PublicCasesController : ControllerBase
{
    private readonly ICaseOperationsFacade _cases;
    public PublicCasesController(ICaseOperationsFacade cases) => _cases = cases;

    [HttpPost]
    [EnableRateLimiting("public")]
    public async Task<ActionResult<CaseReceiptDto>> Report(ReportMissingPersonRequest request, CancellationToken ct) =>
        Ok(await _cases.ReportAsync(request, ct));

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PublicCaseDto>>> List(CancellationToken ct) =>
        Ok(await _cases.ListPublicAsync(ct));

    [HttpGet("{code}")]
    public async Task<ActionResult<PublicCaseDto>> Get(string code, CancellationToken ct) =>
        Ok(await _cases.GetPublicAsync(code, ct));
}
