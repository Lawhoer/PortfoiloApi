using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Entities.DTOs
{
    public class PageEventDTO
    {
        public int Id { get; set; }
        public string EventType { get; set; } = string.Empty;
        public string PagePath { get; set; } = string.Empty;
        public string? ElementId { get; set; }
        public string? ElementTag { get; set; }
        public string SessionId { get; set; } = string.Empty;
        public string? UserAgent { get; set; }
        public string? IpAddress { get; set; }
        public int? ProjectId { get; set; }
        public string? ExtraData { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PageEventCreateDTO
    {
        [Required(ErrorMessage = "Event tipi zorunludur.")]
        public EventType EventType { get; set; }

        [Required(ErrorMessage = "Sayfa yolu zorunludur.")]
        [MaxLength(500)]
        public string PagePath { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? ElementId { get; set; }

        [MaxLength(50)]
        public string? ElementTag { get; set; }

        [Required(ErrorMessage = "Session ID zorunludur.")]
        [MaxLength(100)]
        public string SessionId { get; set; } = string.Empty;

        public int? ProjectId { get; set; }

        [MaxLength(1000)]
        public string? ExtraData { get; set; }
    }

    public class PageEventBatchCreateDTO
    {
        [Required]
        public List<PageEventCreateDTO> Events { get; set; } = new();
    }
}
