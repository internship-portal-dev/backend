namespace InternManager.Features.Apartment.GetDashboard
{
    public record GetDashboardResponse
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
        public string Status { get; set; } = string.Empty;
    }

    public record PageInfo
    {
        public int? NextCursor { get; set; }
        public int? PrevCursor { get; set; }
        public bool NextPage { get; set; }
        public bool PrevPage { get; set; }
    }
}
