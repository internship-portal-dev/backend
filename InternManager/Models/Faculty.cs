using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Faculty
{
    public short Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Department> IdDepartmentsNavi { get; set; } = new List<Department>();

    public virtual ICollection<Intern> IdInternsNavi { get; set; } = new List<Intern>();

    public virtual ICollection<Lecturer> IdLecturersNavi { get; set; } = new List<Lecturer>();
}
