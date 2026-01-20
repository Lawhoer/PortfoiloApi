using AutoMapper;
using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.Abstract;
using Portfoilo.Entities.Exceptions;

namespace Portfoilo.Business.Concrete
{
	public class GenericManager<TEntity, TDto, TCreateDto, TUpdateDto> : IGenericService<TDto, TCreateDto, TUpdateDto>
		where TEntity : class, IEntity
		where TDto : class
		where TCreateDto : class
		where TUpdateDto : class
	{
		protected readonly IGenericRepository<TEntity> _repository;
		protected readonly IMapper _mapper;

		public GenericManager(IGenericRepository<TEntity> repository, IMapper mapper)
		{
			_repository = repository;
			_mapper = mapper;
		}

		public virtual async Task<TDto> AddAsync(TCreateDto createDto)
		{
			// DTO -> Entity
			var entity = _mapper.Map<TEntity>(createDto);

			// FK Kontrollerini merkezi metoda gönderiyoruz
			await CheckForeignKeys(entity);

			var created = await _repository.AddAsync(entity);

			// Entity -> DTO
			return _mapper.Map<TDto>(created);
		}

		public virtual async Task<TDto> UpdateAsync(int id, TUpdateDto updateDto)
		{
			// Kayýt var mý kontrol et
			var exists = await _repository.AnyEntityAsync<TEntity>(id);
			if (!exists)
				throw new NotFoundException($"{id} ID'li kayýt bulunamadý.");

			// DTO -> Entity
			var entity = _mapper.Map<TEntity>(updateDto);
			entity.Id = id; // ID'yi garantiye al

			// FK Kontrollerini merkezi metoda gönderiyoruz
			await CheckForeignKeys(entity);

			var updated = await _repository.UpdateAsync(entity);

			// Entity -> DTO
			return _mapper.Map<TDto>(updated);
		}

		public virtual async Task DeleteAsync(int id)
		{
			// Ýþ kuralý: Kayýt var mý kontrol et
			var existing = await _repository.GetByIdAsync(id);
			if (existing == null)
				throw new NotFoundException($"{id} ID'li kayýt bulunamadý, silme iþlemi baþarýsýz.");

			await _repository.DeleteAsync(existing);
		}

		public virtual async Task<List<TDto>> GetAllAsync()
		{
			var entities = await _repository.GetAllAsync();
			return _mapper.Map<List<TDto>>(entities);
		}

		public virtual async Task<TDto> GetByIdAsync(int id)
		{
			var entity = await _repository.GetByIdAsync(id);
			if (entity == null)
			{
				throw new NotFoundException($"{id} ID'li kayýt bulunamadý.");
			}
			return _mapper.Map<TDto>(entity);
		}


		// --- YARDIMCI METOT (Kod Tekrarýný Önler) ---
		protected virtual async Task CheckForeignKeys(TEntity entity)
		{
			// Profile Kontrolü
			if (entity is IBelongsToProfile profileEntity)
			{
				var exists = await _repository.AnyEntityAsync<Entities.Profile>(profileEntity.ProfileID);
				if (!exists)
					throw new NotFoundException($"{profileEntity.ProfileID} ID'li Profil bulunamadý!");
			}

			// Project Kontrolü
			if (entity is IBelongsToProject projectEntity)
			{
				var exists = await _repository.AnyEntityAsync<Entities.Project>(projectEntity.ProjectID);
				if (!exists)
					throw new NotFoundException($"{projectEntity.ProjectID} ID'li Proje bulunamadý!");
			}
		}


	}
}
