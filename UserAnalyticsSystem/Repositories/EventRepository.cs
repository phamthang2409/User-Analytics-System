using Microsoft.EntityFrameworkCore;
using UserAnalyticsSystem.Data;
using UserAnalyticsSystem.Models;

namespace UserAnalyticsSystem.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly AnalyticsDbContext _context;
        public EventRepository(AnalyticsDbContext context)
        {
            _context = context;
        }

        public async Task AddEventAsync(Event evt)
        {
            await _context.Events.AddAsync(evt);
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetTotalEventsTodayAsync()
        {
            var today = DateTime.UtcNow.Date;
            return await _context.Events.CountAsync(e => e.Timestamp >= today && e.Timestamp < today.AddDays(1));
        }

        public async Task<int> GetActiveUsersTodayAsync()
        {
            var today = DateTime.UtcNow.Date;
            return await _context.Events
                .Where(e => e.Timestamp >= today && e.Timestamp < today.AddDays(1))
                .Select(e => e.UserId)
                .Distinct()
                .CountAsync();
        }

        public async Task<List<(string Page, int Count)>> GetTopPagesAsync(int top = 5)
        {
            var today = DateTime.UtcNow.Date;
            var result = await _context.Events
                .Where(e => e.Timestamp >= today && e.Timestamp < today.AddDays(1))
                .GroupBy(e => e.Page)
                .Select(g => new { Page = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(top)
                .ToListAsync();
            return result.Select(x => (x.Page, x.Count)).ToList();
        }

        public async Task<List<Event>> GetEventsAsync(int pageNumber, int pageSize)
        {
            return await _context.Events
                .OrderByDescending(e => e.Timestamp)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetEventsCountAsync()
        {
            return await _context.Events.CountAsync();
        }
    }
}
