using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Timesheet
{
    public short Id { get; set; }
    public short Hours { get; set; }
    public virtual DateOnly WorkDay { get; set; }
    public short IdIntern { get; set; } 
    public virtual Intern IdInternNavigation { get; set; } = null!;
}
