using UserAnalyticsSystem.Models;

namespace UserAnalyticsSystem.Repositories
{
    public interface IEventRepository
    {
        Task AddEventAsync(Event evt);
        Task<int> GetTotalEventsTodayAsync();
        Task<int> GetActiveUsersTodayAsync();
        Task<List<(string Page, int Count)>> GetTopPagesAsync(int top = 5);
        Task<List<Event>> GetEventsAsync(int pageNumber, int pageSize);
        Task<int> GetEventsCountAsync();
    }
}
