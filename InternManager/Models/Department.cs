using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Department
{
    public int Id { get; set; }

    public int FacultyId { get; set; }

    public string Department1 { get; set; } = null!;

    public virtual Faculty Faculty { get; set; } = null!;

    public virtual ICollection<Intern> Interns { get; set; } = new List<Intern>();

    public virtual ICollection<Lecturer> Lecturers { get; set; } = new List<Lecturer>();
}
