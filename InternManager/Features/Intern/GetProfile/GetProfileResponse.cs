using InternManager.Models;

namespace InternManager.Features.Intern.GetProfile
{
    public class GetProfileResponse
    {
        public string FullName { get; set; } = null!;
        public int HoursTotals { get; set; }
        public int HoursThisMonth { get; set; }
        public int DaysTotals { get; set; }
        public string Faculty { get; set; } = null!;
        public string Department { get; set; } = null!;
        public string Batch { get; set; } = null!;
        public string Project { get; set; } = null!;
        public string Status { get; set; } = null!;
        public int SizeTeam { get; set; }
        public List<Daily> TimeSheet { get; set; } = new();
        public List<Monthly> MonthlySummary { get; set; } = new();
        public List<Report> Report { get; set; } = new();
        public Lecturer Advisor { get; set; } = new();
    }

    public record Daily
    {
        public DateTime Day { get; init; }
        public int Hours { get; init; }
    }

    public record Monthly
    {
        public string Month { get; init; } = null!;
        public int Hours { get; init; }
    }

    public record Report
    {
        public string Title { get; init; } = null!;
        public string Note { get; init; } = null!;
    }

    public record Lecturer
    {
        public string FullName { get; init; } = null!;
        public string Faculty { get; init; } = null!;
        public string PhoneNumber { get; init; } = null!;
    }
}
