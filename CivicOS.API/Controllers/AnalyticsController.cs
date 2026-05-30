using CivicOS.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CivicOS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class AnalyticsController : ControllerBase
    {
        private readonly IIncidentService _incidentService;

        public AnalyticsController(IIncidentService incidentService)
        {
            _incidentService = incidentService;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var summary = await _incidentService.GetAnalyticsAsync();
            return Ok(summary);
        }
    }
}