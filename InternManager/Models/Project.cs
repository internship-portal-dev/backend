using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Project
{
    public short Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Intern> IdInternsNavi { get; set; } = new List<Intern>();
}
