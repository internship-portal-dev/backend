using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Faculty
{
    public int Id { get; set; }

    public string Faculty1 { get; set; } = null!;

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    public virtual ICollection<Intern> Interns { get; set; } = new List<Intern>();

    public virtual ICollection<Lecturer> Lecturers { get; set; } = new List<Lecturer>();
}
