namespace InternManager.Features.ApplicationForm.GetApplicationForms
{
    public class GetApplicationFormsResponse
    {
        public List<Student> ApplicationForm { get; set; } = new();
    }

    public record Student
    {
        public string FullName { get; set; } = null!;
        public string StudentCode { get; set; } = null!;
        public string Faculty { get; set; } = null!;
        public string Department { get; set; } = null!;
        public string Position { get; set; } = null!;
    }
}