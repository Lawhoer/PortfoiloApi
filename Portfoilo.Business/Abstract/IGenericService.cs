using Portfoilo.Entities.Abstract;

namespace Portfoilo.Business.Abstract
{
	public interface IGenericService<T> where T : class, IEntity
	{
		Task<T> AddAsync(T entity);
		Task<T?> UpdateAsync(T entity);  // null dönebilir (kayýt yoksa)
		Task<bool> DeleteAsync(int id);  // bool döner (baþarýlý/baþarýsýz)
		Task<List<T>> GetAllAsync();
		Task<T?> GetByIdAsync(int id);
	}
}
