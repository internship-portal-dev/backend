using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Project
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string InternId { get; set; } = null!;

    public virtual Intern Intern { get; set; } = null!;
}
