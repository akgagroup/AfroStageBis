using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.Common;

namespace Ticketing.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    protected ActionResult FromResult<T>(Result<T> result)
    {
        if (result.Succeeded && result.Value is not null)
        {
            return Ok(result.Value);
        }

        return BadRequest(new { error = result.Error ?? "Request failed." });
    }
}
