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
        public int? SocialId { get; set; }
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
        public int? SocialId { get; set; }

        [MaxLength(1000)]
        public string? ExtraData { get; set; }
    }

    public class PageEventBatchCreateDTO
    {
        [Required]
        public List<PageEventCreateDTO> Events { get; set; } = new();
    }

    // ===== Analytics DTOs =====

    public class PeriodStatDTO
    {
        public int Today { get; set; }
        public int ThisWeek { get; set; }
        public int ThisMonth { get; set; }
        public int ThisYear { get; set; }
        public int AllTime { get; set; }
    }

    public class DailyCountDTO
    {
        public DateOnly Date { get; set; }
        public int Count { get; set; }
    }

    public class PageViewAnalyticsDTO
    {
        public PeriodStatDTO Totals { get; set; } = new();
        public List<DailyCountDTO> Last30Days { get; set; } = new();
    }

    public class ProjectClickAnalyticsDTO
    {
        public int ProjectId { get; set; }
        // Aynı session'ın aynı projeye birden fazla tıklaması 1 sayılır
        public PeriodStatDTO UniqueClicks { get; set; } = new();
    }

    public class SocialClickAnalyticsDTO
    {
        public int SocialId { get; set; }
        // Aynı session'ın aynı sosyal hesaba birden fazla tıklaması 1 sayılır
        public PeriodStatDTO UniqueClicks { get; set; } = new();
    }

    public class AnalyticsSummaryDTO
    {
        public PageViewAnalyticsDTO PageViews { get; set; } = new();
        public List<ProjectClickAnalyticsDTO> ProjectClicks { get; set; } = new();
        public List<SocialClickAnalyticsDTO> SocialClicks { get; set; } = new();
        public int TotalUniqueSessions { get; set; }
    }
}
