using Microsoft.AspNetCore.Mvc;
using TheTrace.Business.Shared;

namespace TheTrace.Presentation.Controllers.Shared;

/// <summary>Katalogu i aftësive është publik: duhet te formulari i raportimit dhe i aplikimit.</summary>
[ApiController]
[Route("api/skills")]
public sealed class SkillsController : ControllerBase
{
    private readonly ISkillCatalogService _skills;
    public SkillsController(ISkillCatalogService skills) => _skills = skills;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SkillDto>>> List(CancellationToken ct) =>
        Ok(await _skills.ListAsync(ct));
}
