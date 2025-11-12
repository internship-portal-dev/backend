using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Department
{
    public short Id { get; set; }

    public string Name { get; set; } = null!;

    public short? IdFaculty { get; set; }

    public virtual Faculty? IdFacultyNavigation { get; set; }

    public virtual ICollection<Intern> IdInternsNavi { get; set; } = new List<Intern>();
    public virtual ICollection<Lecturer> IdLecturersNavi { get; set; } = new List<Lecturer>();
    public virtual ICollection<Position> IdPositionsNavi { get; set; } = new List<Position>();
}
