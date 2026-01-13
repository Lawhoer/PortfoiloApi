using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.DataAccess.Contrete;
using Portfoilo.Entities;
using Portfoilo.Entities.Abstract;
using Portfoilo.Entities.Exceptions;

namespace Portfoilo.Business.Concrete
{
	public class GenericManager<T> : IGenericService<T> where T : class, IEntity
	{
		private readonly IGenericRepository<T> _repository;

		public GenericManager(IGenericRepository<T> repository)
		{
			_repository = repository;
		}

		public virtual async Task<T> AddAsync(T entity)
		{
			if(entity.Id != 0)
			{
				throw new BusinessException("Yeni kayýt oluþtururken ID gönderemezsiniz!");
			}

			// FK Kontrollerini merkezi metoda gönderiyoruz
			await CheckForeignKeys(entity);

			return await _repository.AddAsync(entity);
		}

		public virtual async Task<T> UpdateAsync(T entity)
		{
			if (entity.Id <= 0)
				throw new BusinessException("Güncelleme iþlemi için geçerli bir ID gereklidir!");

			// 1. Ýþ kuralý: Güncellenmek istenen kayýt veritabanýnda var mý? (Senin mevcut kodun)
			var exists = await _repository.AnyEntityAsync<T>(entity.Id);
			if (!exists)
				throw new NotFoundException($"{entity.Id} ID'li kayýt bulunamadý.");

			// FK Kontrollerini merkezi metoda gönderiyoruz
			await CheckForeignKeys(entity);

			return await _repository.UpdateAsync(entity);
		}

		public virtual async Task DeleteAsync(int id)
		{
			// Ýþ kuralý: Kayýt var mý kontrol et
			var existing = await _repository.GetByIdAsync(id);
			if (existing == null)
				throw new NotFoundException($"{id} ID'li kayýt bulunamadý, silme iþlemi baþarýsýz.");

			await _repository.DeleteAsync(existing);
		}

		public virtual async Task<List<T>> GetAllAsync()
		{
			return await _repository.GetAllAsync();
		}

		public virtual async Task<T> GetByIdAsync(int id)
		{
			var result = await _repository.GetByIdAsync(id);
			if (result == null)
			{
				throw new NotFoundException($"{id} ID'li kayýt bulunamadý.");
			}
			return result;
		}


		// --- YARDIMCI METOT (Kod Tekrarýný Önler) ---
		private async Task CheckForeignKeys(T entity)
		{
			// Profile Kontrolü
			if (entity is IBelongsToProfile profileEntity)
			{
				var exists = await _repository.AnyEntityAsync<Profile>(profileEntity.ProfileID);
				if (!exists)
					throw new NotFoundException($"{profileEntity.ProfileID} ID'li Profil bulunamadý!");
			}

			// Project Kontrolü
			if (entity is IBelongsToProject projectEntity)
			{
				var exists = await _repository.AnyEntityAsync<Project>(projectEntity.ProjectID);
				if (!exists)
					throw new NotFoundException($"{projectEntity.ProjectID} ID'li Proje bulunamadý!");
			}
		}


	}
}
