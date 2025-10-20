using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Timesheet
{
    public int Id { get; set; }

    public string IdIntern { get; set; } = null!;

    public int Hours { get; set; }

    public virtual DateOnly WorkDay { get; set; }

    public virtual Intern IdInternNavigation { get; set; } = null!;
}
