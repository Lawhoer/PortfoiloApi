using Portfoilo.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfoilo.Entities
{
    public enum EventType
    {
        PageView = 0,
        Click = 1,
        FormSubmit = 2,
        PageInViewed = 3,
        ProjectClick = 4,
        PageClosed = 5,
        Custom = 6
    }

    public class PageEvent : IEntity
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public EventType EventType { get; set; }

        [Required, MaxLength(500)]
        public string PagePath { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? ElementId { get; set; }

        [MaxLength(50)]
        public string? ElementTag { get; set; }

        [Required, MaxLength(100)]
        public string SessionId { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? UserAgent { get; set; }

        [MaxLength(50)]
        public string? IpAddress { get; set; }

        public int? ProjectId { get; set; }
        public Project? Project { get; set; }

        public int? SocialId { get; set; }
        public Social? Social { get; set; }

        // Ek JSON verisi (koordinatlar, değerler vs.)
        [MaxLength(1000)]
        public string? ExtraData { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
