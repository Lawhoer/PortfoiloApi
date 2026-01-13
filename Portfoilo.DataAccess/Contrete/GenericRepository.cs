using Microsoft.EntityFrameworkCore;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities.Abstract;

namespace Portfoilo.DataAccess.Contrete
{
	public class GenericRepository<T> : IGenericRepository<T> where T : class, IEntity
	{
		protected readonly PortfoiloDbContext _context;

		public GenericRepository(PortfoiloDbContext context)
		{
			_context = context;
		}

		public virtual async Task<T> AddAsync(T entity)
		{
			await _context.Set<T>().AddAsync(entity);
			await _context.SaveChangesAsync();
			return entity;
		}

		public virtual async Task DeleteAsync(T entity)
		{
			// Gelecege Dipnot: Varsa eger profilin diger fk(profil cagırdın mesela onun altında gelen carerr,stat vs) varsa onları da silmeli.
			// Tracking durumunu kontrol et
			var entry = _context.Entry(entity);
			if (entry.State == EntityState.Detached)
			{
				_context.Set<T>().Attach(entity);
			}
			_context.Set<T>().Remove(entity);
			await _context.SaveChangesAsync();
		}

		public virtual async Task<List<T>> GetAllAsync()
		{
			return await _context.Set<T>().AsNoTracking().ToListAsync();
		}

		public virtual async Task<T?> GetByIdAsync(int id)
		{
			// AsNoTracking: Sadece kontrol için, tracking yok
			return await _context.Set<T>()
				.AsNoTracking()
				.FirstOrDefaultAsync(e => e.Id == id);
		}

		public virtual async Task<T> UpdateAsync(T entity)
		{
			_context.Set<T>().Update(entity);
			await _context.SaveChangesAsync();
			return entity;
		}

		public virtual async Task<bool> AnyEntityAsync<TEntity>(int id) where TEntity : class, IEntity
		{
			// Bu satır sihirli satırdır: T ne olursa olsun, T tablosuna gider!
			return await _context.Set<TEntity>().AnyAsync(x => x.Id == id);
		}
	}
}
