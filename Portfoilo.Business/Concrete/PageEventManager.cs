using AutoMapper;
using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;
using Portfoilo.Entities.Exceptions;
using Portfoilo.Entities.Helpers;

namespace Portfoilo.Business.Concrete
{
    public class PageEventManager : IPageEventService
    {
        private readonly IPageEventRepository _repository;
        private readonly IMapper _mapper;

        public PageEventManager(IPageEventRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<PageEventDTO>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<List<PageEventDTO>>(entities);
        }

        public async Task<PageEventDTO> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"{id} ID'li event bulunamadı.");
            return _mapper.Map<PageEventDTO>(entity);
        }

        public async Task<List<PageEventDTO>> GetBySessionIdAsync(string sessionId)
        {
            var entities = await _repository.GetBySessionIdAsync(sessionId);
            return _mapper.Map<List<PageEventDTO>>(entities);
        }

        public async Task<List<PageEventDTO>> GetByEventTypeAsync(EventType eventType)
        {
            var entities = await _repository.GetByEventTypeAsync(eventType);
            return _mapper.Map<List<PageEventDTO>>(entities);
        }

        public async Task<List<PageEventDTO>> GetByPagePathAsync(string pagePath)
        {
            var entities = await _repository.GetByPagePathAsync(pagePath);
            return _mapper.Map<List<PageEventDTO>>(entities);
        }

        public async Task<List<PageEventDTO>> GetByDateRangeAsync(DateTime from, DateTime to)
        {
            var entities = await _repository.GetByDateRangeAsync(from, to);
            return _mapper.Map<List<PageEventDTO>>(entities);
        }

        public async Task<PageEventDTO> TrackAsync(PageEventCreateDTO dto, string? ipAddress, string? userAgent)
        {
            if (dto.ProjectId.HasValue)
            {
                var projectExists = await _repository.AnyEntityAsync<Project>(dto.ProjectId.Value);
                if (!projectExists)
                    throw new NotFoundException($"{dto.ProjectId} ID'li proje bulunamadı.");
            }

            var entity = _mapper.Map<PageEvent>(dto);
            entity.IpAddress = ipAddress;
            entity.UserAgent = userAgent;
            entity.CreatedAt = TimeHelper.NowIstanbul;

            var created = await _repository.AddAsync(entity);
            return _mapper.Map<PageEventDTO>(created);
        }

        public async Task<List<PageEventDTO>> TrackBatchAsync(PageEventBatchCreateDTO dto, string? ipAddress, string? userAgent)
        {
            var results = new List<PageEventDTO>();
            foreach (var item in dto.Events)
            {
                var result = await TrackAsync(item, ipAddress, userAgent);
                results.Add(result);
            }
            return results;
        }

        public async Task<int> DeleteOlderThanAsync(DateTime cutoff)
        {
            return await _repository.DeleteOlderThanAsync(cutoff);
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"{id} ID'li event bulunamadı.");
            await _repository.DeleteAsync(entity);
        }

        public async Task<PageViewAnalyticsDTO> GetPageViewAnalyticsAsync()
        {
            return await _repository.GetPageViewAnalyticsAsync();
        }

        public async Task<List<ProjectClickAnalyticsDTO>> GetProjectClickAnalyticsAsync()
        {
            return await _repository.GetProjectClickAnalyticsAsync();
        }

        public async Task<List<SocialClickAnalyticsDTO>> GetSocialClickAnalyticsAsync()
        {
            return await _repository.GetSocialClickAnalyticsAsync();
        }

        public async Task<AnalyticsSummaryDTO> GetAnalyticsSummaryAsync()
        {
            var pageViews     = await _repository.GetPageViewAnalyticsAsync();
            var projectClicks = await _repository.GetProjectClickAnalyticsAsync();
            var socialClicks  = await _repository.GetSocialClickAnalyticsAsync();
            var uniqueSessions = await _repository.GetUniqueSessionCountAsync();

            return new AnalyticsSummaryDTO
            {
                PageViews           = pageViews,
                ProjectClicks       = projectClicks,
                SocialClicks        = socialClicks,
                TotalUniqueSessions = uniqueSessions
            };
        }
    }
}
