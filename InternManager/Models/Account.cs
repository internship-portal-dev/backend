using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Account
{
    public string Id { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual ICollection<Intern> Interns { get; set; } = new List<Intern>();

    public virtual ICollection<Lecturer> Lecturers { get; set; } = new List<Lecturer>();

    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    public RoleEnum Role { get; set; }

    public virtual ICollection<Seminar> Seminars { get; set; } = new List<Seminar>();

    public virtual ICollection<Timesheet> Timesheets { get; set; } = new List<Timesheet>();
}
