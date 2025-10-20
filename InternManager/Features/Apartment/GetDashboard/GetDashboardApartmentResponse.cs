using InternManager.Models;

namespace InternManager.Features.department.GetDashboard
{
    public record GetDashboarddepartmentResponse
    {
        public int StatusActive { get; set; }
        public int StatusPaused { get; set; }
        public PageInfo PageInfo { get; set; } = new PageInfo();
        public List<Student> Students { get; set; } = new List<Student>();

    }

    public record Student
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;    
        public string Avatar { get; set; } = string.Empty;
        public string Batch { get; set; } = string.Empty;
        public int HoursTotals { get; set; }
        public int HoursThisMonth { get; set; }
        public string Faculty { get; set; } = string.Empty;
        public InternStatusEnum Status { get; set; }
    }

    public record PageInfo
    {
        public string? NextCursor { get; set; }
        public string? PrevCursor { get; set; }
        public bool NextPage { get; set; }
        public bool PrevPage { get; set; }
    }
}
