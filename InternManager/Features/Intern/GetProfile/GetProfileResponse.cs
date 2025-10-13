namespace InternManager.Features.Student.GetProfile
{
    public class GetProfileResponse
    {
        public string FullName { get; set; } = string.Empty;
        public int HoursTotals { get; set; }
        public int HoursThisMonth { get; set; }
        public int DaysTotals { get; set; }
        public string Faculty { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Batch { get; set; } = string.Empty;
        public string Project { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public List<Daily> TimeSheet { get; set; } = new();
        public List<Monthly> MonthlySummary { get; set; } = new();
        public List<Report> Report { get; set; } = new();
        public Teacher Advisor { get; set; } = new();
    }

    public record Daily
    {
        public DateTime Date { get; init; }
        public int Hours { get; init; }
    }

    public record Monthly
    {
        public string MonthYear { get; init; } = null!;
        public int Hours { get; init; }
    }

    public record Report
    {
        public string Title { get; init; } = string.Empty;
        public string Note { get; init; } = string.Empty;
    }

    public record Teacher
    {
        public string FullName { get; init; } = string.Empty;
        public string Avatar { get; init; } = string.Empty;
        public string Faculty { get; init; } = string.Empty;
        public string PhoneNumber { get; init; } = string.Empty;
    }
}
