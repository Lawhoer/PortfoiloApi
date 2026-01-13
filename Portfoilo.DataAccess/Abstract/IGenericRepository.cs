using Portfoilo.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;


namespace Portfoilo.DataAccess.Abstract
{
	public interface IGenericRepository<T> where T : class, IEntity
	{
		Task<T> AddAsync(T entity);
		Task<T> UpdateAsync(T entity);
		Task DeleteAsync(T entity);  // Entity alıyor - kontrol yok
		Task<List<T>> GetAllAsync();
		Task<T?> GetByIdAsync(int id);
		Task<bool> AnyEntityAsync<TTarget>(int id) where TTarget : class, IEntity;
	}
}
