using CivicOS.Core.DTOs.Incident;
using CivicOS.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace CivicOS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class IncidentsController : ControllerBase
    {
        private readonly IIncidentService _incidentService;

        public IncidentsController(IIncidentService incidentService)
        {
            _incidentService = incidentService;
        }
        [HttpGet]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> GetAll()
        {
            var role = User.FindFirstValue(ClaimTypes.Role);
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (role == "SuperAdmin")
            {
                var all = await _incidentService.GetAllIncidentsAsync();
                return Ok(all);
            }
            else
            {
                var assigned = await _incidentService.GetAssignedIncidentsAsync(userId);
                return Ok(assigned);
            }
        }
        [HttpGet("public")]
        public async Task<IActionResult> GetPublic()
        {
            var all = await _incidentService.GetAllIncidentsAsync();
            var active = all.Where(i => i.Status != "Resolved" && i.Status != "Closed");
            return Ok(active);
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMine()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var incidents = await _incidentService.GetMyIncidentsAsync(userId);
            return Ok(incidents);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var incident = await _incidentService.GetIncidentByIdAsync(id);
            if (incident == null) return NotFound();
            return Ok(incident);
        }
        [HttpGet("{id}/comments")]
        public async Task<IActionResult> GetComments(Guid id)
        {
            var comments = await _incidentService.GetCommentsAsync(id);
            return Ok(comments);
        }

        [HttpPost("{id}/comments")]
        public async Task<IActionResult> AddComment(Guid id, [FromBody] AddCommentDto dto)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var authorName = User.FindFirstValue(ClaimTypes.Name)!;
            var authorRole = User.FindFirstValue(ClaimTypes.Role)!;

            var result = await _incidentService.AddCommentAsync(id, dto, userId, authorName, authorRole);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateIncidentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _incidentService.CreateIncidentAsync(dto, userId);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
       
        [HttpPost("{id}/duplicate")]
        public async Task<IActionResult> ReportDuplicate(Guid id)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var incident = await _incidentService.GetIncidentByIdAsync(id);

            if (incident == null) return NotFound();
            if (incident.ReportedById == userId)
                return BadRequest(new { message = "You cannot confirm your own incident." });

            var result = await _incidentService.ReportDuplicateAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateIncidentStatusDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _incidentService.UpdateStatusAsync(id, dto, userId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost("recalculate")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Recalculate()
        {
            await _incidentService.RecalculateAllScoresAsync();
            return Ok(new { message = "All scores recalculated." });
        }
    }
}