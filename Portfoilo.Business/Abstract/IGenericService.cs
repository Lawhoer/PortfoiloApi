using Portfoilo.Entities.Abstract;

namespace Portfoilo.Business.Abstract
{
	public interface IGenericService<TDto, TCreateDto, TUpdateDto>
		where TDto : class
		where TCreateDto : class
		where TUpdateDto : class
	{
		Task<List<TDto>> GetAllAsync();
		Task<TDto> GetByIdAsync(int id);
		Task<TDto> AddAsync(TCreateDto createDto);
		Task<TDto> UpdateAsync(int id, TUpdateDto updateDto);
		Task DeleteAsync(int id);
	}
}
