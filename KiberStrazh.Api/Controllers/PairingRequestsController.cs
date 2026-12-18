using KiberStrazh.Api.DTOs;
using KiberStrazh.Core.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace KiberStrazh.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PairingRequestsController : ControllerBase
    {
        private readonly IPairingRequestService pairingRequestService;

        public PairingRequestsController(IPairingRequestService _pairingRequestService)
        {
            pairingRequestService = _pairingRequestService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePairingRequestDto model)
        {
            string code = await pairingRequestService.CreatePairingRequestAsync(model.MachineName);

            return Ok(new {Code = code});
        }

        [HttpGet]
        public async Task<IActionResult> GetPendingRequests()
        {
            var requests = await pairingRequestService.GetPendingRequestsAsync();

            return Ok(requests);
        }

        [HttpPost("{requestId}/approve")]
        public async Task<IActionResult> Approve(string requestId, [FromBody] ApprovePairingRequestDto model)
        {
            string? token = await pairingRequestService.ApprovePairingRequestAsync(requestId, model.DeviceId);

            if (token == null)
            {
                return BadRequest();
            }

            return Ok(new { Token = token});
        }

        [HttpPost("{requestId}/reject")]
        public async Task<IActionResult> Reject(string requestId)
        {
            bool isRejected = await pairingRequestService.RejectPairingRequestAsync(requestId);

            if (!isRejected)
            {
                return BadRequest();
            }

            return Ok();
        }
    }
}
