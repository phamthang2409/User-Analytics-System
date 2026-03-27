using AutoMapper;
using UserAnalyticsSystem.DTOs;
using UserAnalyticsSystem.Models;
using UserAnalyticsSystem.Repositories;

namespace UserAnalyticsSystem.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _repository;
        private readonly IMapper _mapper;
        public EventService(IEventRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task AddEventAsync(EventCreateDto dto)
        {
            var evt = _mapper.Map<Event>(dto);
            evt.Id = Guid.NewGuid();
            evt.Timestamp = DateTime.UtcNow;
            await _repository.AddEventAsync(evt);
        }

        public async Task<int> GetTotalEventsTodayAsync()
        {
            return await _repository.GetTotalEventsTodayAsync();
        }

        public async Task<int> GetActiveUsersTodayAsync()
        {
            return await _repository.GetActiveUsersTodayAsync();
        }

        public async Task<List<TopPageDto>> GetTopPagesAsync(int top = 5)
        {
            var topPages = await _repository.GetTopPagesAsync(top);
            return topPages.Select(x => new TopPageDto { Page = x.Page, EventCount = x.Count }).ToList();
        }

        public async Task<(List<EventDto> Events, int TotalCount)> GetEventsAsync(int pageNumber, int pageSize)
        {
            var events = await _repository.GetEventsAsync(pageNumber, pageSize);
            var totalCount = await _repository.GetEventsCountAsync();
            var eventDtos = _mapper.Map<List<EventDto>>(events);
            return (eventDtos, totalCount);
        }
    }
}
