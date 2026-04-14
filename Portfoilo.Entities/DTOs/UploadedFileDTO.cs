using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Entities.DTOs
{
    public class UploadedFileDTO
    {
        public int Id { get; set; }
        public int ProfileID { get; set; }
        public string OriginalFileName { get; set; } = string.Empty;
        public string StoredFileName { get; set; } = string.Empty;
        public string Extension { get; set; } = string.Empty;
        public string FileCategory { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime UploadedAt { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }

    // Dosya upload'u IFormFile üzerinden yapıldığı için CreateDTO gerekmez.
    // Ancak soft-delete'i geri almak veya meta güncelleme yapmak için UpdateDTO lazım.
    public class UploadedFileUpdateDTO
    {
        [Required(ErrorMessage = "Profil ID zorunludur.")]
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir Profil ID giriniz.")]
        public int ProfileID { get; set; }

        [Required(ErrorMessage = "Orijinal dosya adı zorunludur.")]
        [MaxLength(260, ErrorMessage = "Dosya adı en fazla 260 karakter olabilir.")]
        public string OriginalFileName { get; set; } = null!;

        public bool IsDeleted { get; set; }
    }
}
