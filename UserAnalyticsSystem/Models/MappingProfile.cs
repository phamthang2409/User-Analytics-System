using AutoMapper;
using UserAnalyticsSystem.DTOs;
using UserAnalyticsSystem.Models;

namespace UserAnalyticsSystem
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<EventCreateDto, Event>();
            CreateMap<Event, EventDto>();
        }
    }
}
