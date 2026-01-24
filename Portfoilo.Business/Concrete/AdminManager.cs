using AutoMapper;
using Microsoft.Extensions.Options;
using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;
using Portfoilo.Entities.Exceptions;
using Portfoilo.Entities.Settings;

namespace Portfoilo.Business.Concrete
{
	public class AdminManager : GenericManager<Admin, AdminDTO, AdminCreateDTO, AdminUpdateDTO>, IAdminService
	{
		private readonly IAdminRepository _adminRepository;
		private readonly IJwtService _jwtService;
		private readonly JwtSettings _jwtSettings;

		public AdminManager(
			IAdminRepository adminRepository,
			IMapper mapper,
			IJwtService jwtService,
			IOptions<JwtSettings> jwtSettings) : base(adminRepository, mapper)
		{
			_adminRepository = adminRepository;
			_jwtService = jwtService;
			_jwtSettings = jwtSettings.Value;
		}

		/// <summary>
		/// Admin giriþi yapar ve JWT token döner
		/// </summary>
		public async Task<LoginResponseDTO> LoginAsync(AdminLoginDTO loginDto)
		{
			// Kullanýcý adý ve þifre doðrulama
			var isValid = await ValidateCredentialsAsync(loginDto.Username, loginDto.Password);
			if (!isValid)
			{
				throw new BusinessException("Kullanýcý adý veya þifre hatalý!");
			}

			// Admin bilgilerini al
			var admin = await GetByUsernameAsync(loginDto.Username);
			if (admin == null)
			{
				throw new NotFoundException("Admin bulunamadý!");
			}

			// JWT token oluþtur
			var token = _jwtService.GenerateToken(admin.Id, admin.Username);

			// Response döndür
			return new LoginResponseDTO
			{
				Token = token,
				ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes),
				Admin = admin
			};
		}

		/// <summary>
		/// Admin þifresini deðiþtirir
		/// </summary>
		public async Task ChangePasswordAsync(int id, string currentPassword, string newPassword)
		{
			var admin = await _adminRepository.GetByIdAsync(id);
			if (admin == null)
				throw new NotFoundException($"{id} ID'li admin bulunamadý.");

			// Mevcut þifre doðrulama
			var isValid = await ValidateCredentialsAsync(admin.Username, currentPassword);
			if (!isValid)
				throw new BusinessException("Mevcut þifre hatalý!");

			// TODO: Þifre hash iþlemi eklenecek
			string newPasswordHash = newPassword;
			await _adminRepository.ChangePassword(id, newPasswordHash);
		}

		/// <summary>
		/// Kullanýcý adý ve þifre doðrular
		/// </summary>
		public async Task<bool> ValidateCredentialsAsync(string username, string password)
		{
			return await _adminRepository.ValidateCredentials(username, password);
		}

		/// <summary>
		/// Kullanýcý adýna göre admin getirir
		/// </summary>
		public async Task<AdminDTO?> GetByUsernameAsync(string username)
		{
			var entity = await _adminRepository.GetByUsernameAsync(username);
			if (entity == null)
				return null;
			return _mapper.Map<AdminDTO>(entity);
		}
	}
}
