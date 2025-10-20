using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Lecturer
{
    public string Id { get; set; } = null!;
    public string LecturerCode { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Avatar { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public int IdFaculty { get; set; }

    public int IdDepartment { get; set; }

    public virtual Department IdDepartmentNavigation { get; set; } = null!;

    public virtual Faculty IdFacultyNavigation { get; set; } = null!;

    public virtual Account IdNavigation { get; set; } = null!;

    public virtual ICollection<Intern> Interns { get; set; } = new List<Intern>();
}
