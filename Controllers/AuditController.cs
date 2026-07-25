using Microsoft.AspNetCore.Mvc;
using PagePulse.Models;
using PagePulse.Services;

namespace SeoAuditTool.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditController : ControllerBase
    {
        private readonly IAuditService _auditService;

        public AuditController(IAuditService auditService)
        {
            _auditService = auditService;
        }

        [HttpPost]
        public async Task<IActionResult> Audit([FromBody] AuditRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Url))
            {
                return BadRequest(new
                {
                    error = "URL is required."
                });
            }

            var result = await _auditService.AuditAsync(request.Url);

            if (!string.IsNullOrEmpty(result.Error))
            {
                return result.Error switch
                {
                    "Invalid URL." =>
                        BadRequest(new { error = result.Error }),

                    "Request timed out." =>
                        StatusCode(408, new { error = result.Error }),

                    "URL does not return HTML." =>
                        StatusCode(415, new { error = result.Error }),

                    _ =>
                        StatusCode(500, new { error = result.Error })
                };
            }

            return Ok(result);
        }
    }
}