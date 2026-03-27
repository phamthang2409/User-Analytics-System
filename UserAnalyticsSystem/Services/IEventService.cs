using UserAnalyticsSystem.DTOs;

namespace UserAnalyticsSystem.Services
{
    public interface IEventService
    {
        Task AddEventAsync(EventCreateDto dto);
        Task<int> GetTotalEventsTodayAsync();
        Task<int> GetActiveUsersTodayAsync();
        Task<List<TopPageDto>> GetTopPagesAsync(int top = 5);
        Task<(List<EventDto> Events, int TotalCount)> GetEventsAsync(int pageNumber, int pageSize);
    }
}
