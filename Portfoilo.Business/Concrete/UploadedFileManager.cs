using AutoMapper;
using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;
using Portfoilo.Entities.Exceptions;

namespace Portfoilo.Business.Concrete
{
    public class UploadedFileManager : IUploadedFileService
    {
        private readonly IUploadedFileRepository _repository;
        private readonly IMapper _mapper;

        // Uzantıya göre kategori haritası
        private static readonly Dictionary<string, FileCategory> ExtensionMap = new(StringComparer.OrdinalIgnoreCase)
        {
            // Resimler
            { ".jpg",  FileCategory.Image }, { ".jpeg", FileCategory.Image },
            { ".png",  FileCategory.Image }, { ".gif",  FileCategory.Image },
            { ".bmp",  FileCategory.Image }, { ".webp", FileCategory.Image },
            { ".svg",  FileCategory.Image }, { ".ico",  FileCategory.Image },
            { ".tiff", FileCategory.Image }, { ".tif",  FileCategory.Image },

            // Sesler
            { ".mp3",  FileCategory.Audio }, { ".wav",  FileCategory.Audio },
            { ".ogg",  FileCategory.Audio }, { ".flac", FileCategory.Audio },
            { ".aac",  FileCategory.Audio }, { ".m4a",  FileCategory.Audio },
            { ".wma",  FileCategory.Audio },

            // Videolar
            { ".mp4",  FileCategory.Video }, { ".avi",  FileCategory.Video },
            { ".mov",  FileCategory.Video }, { ".mkv",  FileCategory.Video },
            { ".wmv",  FileCategory.Video }, { ".webm", FileCategory.Video },
            { ".flv",  FileCategory.Video },

            // Dökümanlar
            { ".pdf",  FileCategory.Document }, { ".doc",  FileCategory.Document },
            { ".docx", FileCategory.Document }, { ".txt",  FileCategory.Document },
            { ".xls",  FileCategory.Document }, { ".xlsx", FileCategory.Document },
            { ".ppt",  FileCategory.Document }, { ".pptx", FileCategory.Document },
            { ".csv",  FileCategory.Document }, { ".json", FileCategory.Document },
            { ".xml",  FileCategory.Document },
        };

        private static readonly Dictionary<FileCategory, string> CategoryFolders = new()
        {
            { FileCategory.Image,    "images"    },
            { FileCategory.Audio,    "audio"     },
            { FileCategory.Video,    "video"     },
            { FileCategory.Document, "documents" },
            { FileCategory.Other,    "other"     },
        };

        public UploadedFileManager(IUploadedFileRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<UploadedFileDTO>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<List<UploadedFileDTO>>(entities);
        }

        public async Task<UploadedFileDTO> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"{id} ID'li dosya bulunamadı.");
            return _mapper.Map<UploadedFileDTO>(entity);
        }

        public async Task<List<UploadedFileDTO>> GetByProfileIdAsync(int profileId)
        {
            var entities = await _repository.GetByProfileIdAsync(profileId);
            return _mapper.Map<List<UploadedFileDTO>>(entities);
        }

        public async Task<List<UploadedFileDTO>> GetByProfileIdWithDeletedAsync(int profileId)
        {
            var entities = await _repository.GetByProfileIdWithDeletedAsync(profileId);
            return _mapper.Map<List<UploadedFileDTO>>(entities);
        }

        public async Task<UploadedFileDTO> UploadAsync(
            int profileId,
            Stream fileStream,
            string originalFileName,
            long fileSize,
            string webRootPath)
        {
            // Profil var mı kontrolü
            var profileExists = await _repository.AnyEntityAsync<Portfoilo.Entities.Profile>(profileId);
            if (!profileExists)
                throw new NotFoundException($"{profileId} ID'li Profil bulunamadı.");

            var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension))
                throw new BusinessException("Dosya uzantısı belirlenemedi.");

            var category = ExtensionMap.TryGetValue(extension, out var cat) ? cat : FileCategory.Other;
            var folder = CategoryFolders[category];

            // Kayıt klasörü: {webRootPath}/files/{folder}/
            var uploadDir = Path.Combine(webRootPath, "files", folder);
            Directory.CreateDirectory(uploadDir);

            var storedFileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(uploadDir, storedFileName);

            await using (var fs = new FileStream(fullPath, FileMode.Create))
            {
                await fileStream.CopyToAsync(fs);
            }

            // DB'de saklanan göreli yol (URL formatında erişilebilir)
            var relativePath = $"files/{folder}/{storedFileName}";

            var entity = new UploadedFile
            {
                ProfileID      = profileId,
                OriginalFileName = originalFileName,
                StoredFileName  = storedFileName,
                Extension      = extension,
                FileCategory   = category,
                FilePath       = relativePath,
                FileSize       = fileSize,
                UploadedAt     = DateTime.UtcNow,
                IsDeleted      = false,
            };

            var created = await _repository.AddAsync(entity);
            return _mapper.Map<UploadedFileDTO>(created);
        }

        public async Task SoftDeleteAsync(int id)
        {
            var exists = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"{id} ID'li dosya bulunamadı.");
            await _repository.SoftDeleteAsync(id);
        }

        public async Task DeleteAsync(int id, string webRootPath)
        {
            var entity = await _repository.GetByIdIncludeDeletedAsync(id)
                ?? throw new NotFoundException($"{id} ID'li dosya bulunamadı.");

            // Fiziksel dosyayı sil
            var fullPath = Path.Combine(webRootPath, entity.FilePath.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(fullPath))
                File.Delete(fullPath);

            await _repository.DeleteAsync(entity);
        }
    }
}
