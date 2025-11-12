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
        public short IdFaculty { get; set; }
        public short IdDepartment { get; set; }
        public short IdPosition { get; set; }
        public bool IsFirst { get; set; }
        public FormStatusEnum Status { get; set; }
        public DateTime CreatedAt { get; set; } 
        public virtual Faculty IdFacultyNavi { get; set; } = null!;
        public virtual Department IdDepartmentNavi { get; set; } = null!;
        public virtual Position IdPositionNavi { get; set; } = null!;
    }
}
