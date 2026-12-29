using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TheTrace.Business.Volunteers;

namespace TheTrace.Presentation.Controllers.Volunteers;

// Moduli B · Vullnetarët dhe Mobilizimi (Eliza Halili) · aplikimi publik (pa llogari të hapur)
[ApiController]
[Route("api/public/volunteer-applications")]
public sealed class PublicVolunteerApplicationsController : ControllerBase
{
    private readonly IVolunteerApplicationService _applications;
    public PublicVolunteerApplicationsController(IVolunteerApplicationService applications) => _applications = applications;

    [HttpPost]
    [EnableRateLimiting("public")]
    public async Task<ActionResult<ApplicationReceiptDto>> Submit(VolunteerApplicationRequest request, CancellationToken ct) =>
        Ok(await _applications.SubmitAsync(request, ct));
}
