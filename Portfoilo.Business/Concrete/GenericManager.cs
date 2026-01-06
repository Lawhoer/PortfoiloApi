using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.DataAccess.Contrete;
using Portfoilo.Entities.Abstract;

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
				throw new Exception("Yeni kayýt oluþtururken ID gönderilmemelidir. ID sistem tarafýndan otomatik atanýr.");
			}
			return await _repository.AddAsync(entity);
		}

		public virtual async Task<T?> UpdateAsync(T entity)
		{
			if (entity.Id <= 0)
				throw new Exception(" Geçerli bir ID girilmelidir.");

			// 1. Ýþ kuralý: Güncellenmek istenen kayýt veritabanýnda var mý? (Senin mevcut kodun)
			var existing = await _repository.GetByIdAsync(entity.Id);
			if (existing == null) return null;

			// 2. Akýllý FK Kontrolü (Pattern Matching)
			if (entity is IBelongsToProfile profileEntity)
			{
				// Eðer bu nesne bir ProfileID taþýyorsa, o profilin varlýðýný kontrol et
				var profileExists = await _repository.GetByIdAsync(profileEntity.ProfileID);
				if (profileExists == null)
				{
					// Burasý önemli: 500 hatasý yerine kontrollü bir hata fýrlatýyoruz
					throw new Exception($"{profileEntity.ProfileID} ID'li profil bulunamadý. Güncelleme yapýlamaz!");
				}
			}

			// 2. Akýllý FK Kontrolü (Pattern Matching)
			if (entity is IBelongsToProject projectEntity)
			{
				// Eðer bu nesne bir ProjectID taþýyorsa, o projenin varlýðýný kontrol et
				var profileExists = await _repository.GetByIdAsync(projectEntity.ProjectID);
				if (profileExists == null)
				{
					// Burasý önemli: 500 hatasý yerine kontrollü bir hata fýrlatýyoruz
					throw new Exception($"{projectEntity.ProjectID} ID'li proje bulunamadý. Güncelleme yapýlamaz!");
				}
			}

			return await _repository.UpdateAsync(entity);
		}

		public virtual async Task<bool> DeleteAsync(int id)
		{
			// Ýþ kuralý: Kayýt var mý kontrol et
			var existing = await _repository.GetByIdAsync(id);
			if (existing == null)
				return false;

			await _repository.DeleteAsync(existing);
			return true;
		}

		public virtual async Task<List<T>> GetAllAsync()
		{
			return await _repository.GetAllAsync();
		}

		public virtual async Task<T?> GetByIdAsync(int id)
		{
			return await _repository.GetByIdAsync(id);
		}
	}
}
