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
		private readonly IPasswordHasher _passwordHasher;

		public AdminManager(
			IAdminRepository adminRepository,
			IMapper mapper,
			IJwtService jwtService,
			IOptions<JwtSettings> jwtSettings,
			IPasswordHasher passwordHasher) : base(adminRepository, mapper)
		{
			_adminRepository = adminRepository;
			_jwtService = jwtService;
			_jwtSettings = jwtSettings.Value;
			_passwordHasher = passwordHasher;
		}

		/// <inheritdoc />
		public async Task<LoginResponseDTO> LoginAsync(AdminLoginDTO loginDto)
		{
			var admin = await _adminRepository.GetByUsernameAsync(loginDto.Username);
			if (admin == null)
				throw new BusinessException("Kullanýcý adý veya þifre hatalý!");

			if (!_passwordHasher.VerifyPassword(loginDto.Password, admin.Password_hash))
				throw new BusinessException("Kullanýcý adý veya þifre hatalý!");

			var token = _jwtService.GenerateToken(admin.Id, admin.Username);

			return new LoginResponseDTO
			{
				Token = token,
				ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes),
				Admin = _mapper.Map<AdminDTO>(admin)
			};
		}

		/// <inheritdoc />
		public override async Task<AdminDTO> AddAsync(AdminCreateDTO createDto)
		{
			if (await _adminRepository.UsernameExistsAsync(createDto.Username))
				throw new BusinessException($"'{createDto.Username}' kullanýcý adý zaten kullanýlýyor!");

			var admin = _mapper.Map<Admin>(createDto);
			admin.Password_hash = _passwordHasher.HashPassword(createDto.Password);

			var created = await _adminRepository.AddAsync(admin);
			return _mapper.Map<AdminDTO>(created);
		}

		/// <inheritdoc />
		public async Task ChangePasswordAsync(int id, string currentPassword, string newPassword)
		{
			var admin = await _adminRepository.GetByIdAsync(id);
			if (admin == null)
				throw new NotFoundException($"{id} ID'li admin bulunamadý.");

			if (!_passwordHasher.VerifyPassword(currentPassword, admin.Password_hash))
				throw new BusinessException("Mevcut þifre hatalý!");

			var newPasswordHash = _passwordHasher.HashPassword(newPassword);
			await _adminRepository.ChangePasswordAsync(id, newPasswordHash);
		}

		/// <inheritdoc />
		public async Task<AdminDTO?> GetByUsernameAsync(string username)
		{
			var entity = await _adminRepository.GetByUsernameAsync(username);
			return entity == null ? null : _mapper.Map<AdminDTO>(entity);
		}
	}
}
