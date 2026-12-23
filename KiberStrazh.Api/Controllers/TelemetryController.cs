using KiberStrazh.Core.Contracts;
using KiberStrazh.Core.DTOs.Telemetry;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KiberStrazh.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Agent")]
    public class TelemetryController : ControllerBase
    {
        private readonly ITelemetryService telemetryService;

        public TelemetryController(ITelemetryService _telemetryService)
        {
            telemetryService = _telemetryService;
        }

        [HttpPost]
        public async Task<IActionResult> ReceiveTelemetry(AgentTelemetryDto telemetry)
        {
            string? agentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(agentId))
            {
                return Unauthorized();
            }

            await telemetryService.SaveTelemetryAsync(agentId, telemetry);

            return Ok();
        }
    }
}
