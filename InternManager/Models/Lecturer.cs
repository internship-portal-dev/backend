using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Lecturer
{
    public short Id { get; set; }
    public string LecturerCode { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;
    public short IdAccount { get; set; }

    public short IdFaculty { get; set; }

    public short IdDepartment { get; set; }
    public virtual Account IdAccountNavigation { get; set; } = null!;
    public virtual Department IdDepartmentNavigation { get; set; } = null!;
    public virtual Faculty IdFacultyNavigation { get; set; } = null!;
    public virtual ICollection<Intern> IdInternsNavi { get; set; } = new List<Intern>();
}
