using AutoMapper;
using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;
using Portfoilo.Entities.Exceptions;

namespace Portfoilo.Business.Concrete
{
	public class AdminManager : GenericManager<Admin, AdminDTO, AdminCreateDTO, AdminUpdateDTO>, IAdminService
	{
		private readonly IAdminRepository _adminRepository;

		public AdminManager(IAdminRepository adminRepository, IMapper mapper) : base(adminRepository, mapper)
		{
			_adminRepository = adminRepository;
		}

		public async Task ChangePassword(int id, string currentPassword, string newPassword)
		{
			var exists = await _adminRepository.AnyEntityAsync<Admin>(id);
			if (!exists)
				throw new NotFoundException($"{id} ID'li admin bulunamadý.");
			
			// TODO: Þifre doðrulama ve hash oluþturma
			string newPasswordHash = newPassword; // Hash iþlemi eklenecek
			await _adminRepository.ChangePassword(id, newPasswordHash);
		}

		public async Task<bool> ValidateCredentials(string username, string passwordHash)
		{
			return await _adminRepository.ValidateCredentials(username, passwordHash);
		}

		public async Task<AdminDTO?> GetByUsernameAsync(string username)
		{
			var entity = await _adminRepository.GetByUsernameAsync(username);
			if (entity == null)
				return null;
			return _mapper.Map<AdminDTO>(entity);
		}
	}
}
