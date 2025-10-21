namespace InternManager.Models
{
    public class ApplicationForm
    {
        public short Id { get; set; }
        public string StudentCode { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Class { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string IdCard { get; set; } = null!;
        public string Faculty { get; set; } = null!;
        public string Position { get; set; } = null!;
        public bool InternshipAttempt { get; set; }

    }
}
