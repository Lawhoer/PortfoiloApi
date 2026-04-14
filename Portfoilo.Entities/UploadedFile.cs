using Portfoilo.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfoilo.Entities
{
    public enum FileCategory
    {
        Image = 0,
        Audio = 1,
        Video = 2,
        Document = 3,
        Other = 4
    }

    public class UploadedFile : IEntity, IBelongsToProfile
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [ForeignKey("Profile")]
        public int ProfileID { get; set; }
        public Profile? Profile { get; set; }

        [Required, MaxLength(260)]
        public string OriginalFileName { get; set; } = string.Empty;

        [Required, MaxLength(300)]
        public string StoredFileName { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Extension { get; set; } = string.Empty;

        public FileCategory FileCategory { get; set; }

        // Sunucu üzerindeki göreli yol: files/images/abc123.jpg
        [Required, MaxLength(600)]
        public string FilePath { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }
    }
}
