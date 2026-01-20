using AutoMapper;
using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Concrete
{
	public class StatManager : GenericManager<Stat, StatDTO, StatCreateDTO, StatUpdateDTO>, IStatService
	{
		private readonly IStatRepository _statRepository;

		public StatManager(IStatRepository statRepository, IMapper mapper) : base(statRepository, mapper)
		{
			_statRepository = statRepository;
		}

		public async Task<List<StatDTO>> GetByProfileIdAsync(int profileId)
		{
			var entities = await _statRepository.GetByProfileIdAsync(profileId);
			return _mapper.Map<List<StatDTO>>(entities);
		}

		public async Task<List<StatDTO>> GetByProfileIdOrderedAsync(int profileId)
		{
			var entities = await _statRepository.GetByProfileIdOrderedAsync(profileId);
			return _mapper.Map<List<StatDTO>>(entities);
		}
	}
}
