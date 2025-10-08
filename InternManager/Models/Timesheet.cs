using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Timesheet
{
    public int Id { get; set; }

    public int Hours { get; set; }

    public DateOnly WorkDay { get; set; }

    public string InternId { get; set; } = null!;
}
