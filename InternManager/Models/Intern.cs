using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Intern
{
    public short Id { get; set; } 
    public string StudentCode { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Batch { get; set; } = null!;
    public string Class { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string IdCard { get; set; } = null!;
    public InternStatusEnum Status { get; set; }
    public Boolean IsFirst { get; set; }
    public short IdAccount { get; set; }
    public short IdLecturer { get; set; } 
    public short? IdFaculty { get; set; }
    public short IdDepartment { get; set; }
    public short IdPosition { get; set; }
    public short? IdProject { get; set; }
    public virtual Account IdAccountNavigation { get; set; } = null!;
    public virtual Lecturer IdLecturerNavigation { get; set; } = null!;
    public virtual Faculty? IdFacultyNavigation { get; set; }
    public virtual Department IdDepartmentNavigation { get; set; } = null!;
    public virtual Position IdPositionNavigation { get; set; } = null!;
    public virtual Project? IdProjectNavigation { get; set; }
    public virtual ICollection<Timesheet> IdTimesheetsNavi { get; set; } = new List<Timesheet>();
    public virtual ICollection<Report> IdReportsNavi { get; set; } = new List<Report>();
}
