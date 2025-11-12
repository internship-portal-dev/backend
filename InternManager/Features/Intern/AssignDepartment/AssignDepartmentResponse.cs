namespace InternManager.Features.Intern.AssignDepartment
{
    public class AssignDepartmentResponse
    {
        public List<AssignDepartment> Departments { get; set; } = new();
    }

    public record AssignDepartment 
    {
        public string FullName { get; set; } = null!;
        public int TotalInterns { get; set; }
        public int ActiveInterns { get; set; }
        public int PausedInterns { get; set; } 
    }
}
