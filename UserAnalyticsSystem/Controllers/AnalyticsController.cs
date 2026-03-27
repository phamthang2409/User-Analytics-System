using Microsoft.AspNetCore.Mvc;
using UserAnalyticsSystem.Services;

namespace UserAnalyticsSystem.Controllers
{
    [ApiController]
    [Route("api/analytics")]
    public class AnalyticsController : ControllerBase
    {
        private readonly IEventService _eventService;
        private readonly ILogger<AnalyticsController> _logger;

        public AnalyticsController(IEventService eventService, ILogger<AnalyticsController> logger)
        {
            _eventService = eventService;
            _logger = logger;
        }

        [HttpGet("total-events-today")]
        public async Task<IActionResult> GetTotalEventsToday()
        {
            try
            {
                var total = await _eventService.GetTotalEventsTodayAsync();
                return Ok(new { total });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching total events today");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("active-users-today")]
        public async Task<IActionResult> GetActiveUsersToday()
        {
            try
            {
                var total = await _eventService.GetActiveUsersTodayAsync();
                return Ok(new { total });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching active users today");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("top-pages")]
        public async Task<IActionResult> GetTopPages()
        {
            try
            {
                var topPages = await _eventService.GetTopPagesAsync();
                return Ok(topPages);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching top pages");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
