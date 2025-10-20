using InternManager.Features.department.GetDashboard;
using InternManager.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace InternManager.Features.Faculty.GetDashboard
{
    public record GetDashboardFacultyResponse
    {
        public int StatusActive { get; set; }
        public int StatusPaused { get; set; }
        public PageInfo PageInfo { get; set; } = new PageInfo();
        public List<Student> Students = new List<Student>();
        public List<Department> Departments = new List<Department>();
    }

    public record Student
    {
        public string Id { get; set; } = null!;
        public string FullName { get; set; } = null!; 
        public string Avatar { get; set; } = null!;
        public string Batch { get; set; } = null!;
        public int HoursTotals { get; set; }
        public int HoursThisMonth { get; set; }
        public string Faculty { get; set; } = null!;
        public string department { get; set; } = null!;
        public InternStatusEnum Status { get; set; }
    }


    public record Department
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public int StudentCount { get; set; }
        public int ActiveCount { get; set; }
        public int PausedCount { get; set; }
    }

    public record PageInfo
    {
        public string? NextCursor { get; set; }
        public string? PrevCursor { get; set; }
        public bool NextPage { get; set; }
        public bool PrevPage { get; set; }
    }
}

