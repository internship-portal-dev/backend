using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Intern
{
    public string Id { get; set; } = null!;
    public string StudentCode { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Avatar { get; set; } = null!;

    public int Year { get; set; }

    public string Batch { get; set; } = null!;
    public InternStatusEnum Status { get; set; }
    public string IdLecturer { get; set; } = null!;

    public int IdFaculty { get; set; }

    public int IdDepartment { get; set; }

    public int? IdProject { get; set; }
    public virtual Department IdDepartmentNavigation { get; set; } = null!;

    public virtual Faculty IdFacultyNavigation { get; set; } = null!;

    public virtual Lecturer IdLecturerNavigation { get; set; } = null!;

    public virtual Account IdNavigation { get; set; } = null!;

    public virtual Project? IdProjectNavigation { get; set; }

    public virtual ICollection<Timesheet> Timesheets { get; set; } = new List<Timesheet>();

    public virtual ICollection<Report> IdReports { get; set; } = new List<Report>();
}
