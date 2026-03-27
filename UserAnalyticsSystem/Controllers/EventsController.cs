using Microsoft.AspNetCore.Mvc;
using UserAnalyticsSystem.DTOs;
using UserAnalyticsSystem.Services;

namespace UserAnalyticsSystem.Controllers
{
    [ApiController]
    [Route("api/events")]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;
        private readonly ILogger<EventsController> _logger;

        public EventsController(IEventService eventService, ILogger<EventsController> logger)
        {
            _eventService = eventService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] EventCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                await _eventService.AddEventAsync(dto);
                _logger.LogInformation("Event tracked: {UserId} {EventType} {Page}", dto.UserId, dto.EventType, dto.Page);
                return Ok(new { message = "Event tracked successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error tracking event");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEvents([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                var (events, totalCount) = await _eventService.GetEventsAsync(pageNumber, pageSize);
                return Ok(new { events, totalCount, pageNumber, pageSize });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching events");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
