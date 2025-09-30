using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Timesheet
{
    public int Id { get; set; }

    public int Hours { get; set; }

    public DateOnly WorkDay { get; set; }

    public string AccountId { get; set; } = null!;

    public virtual Account Account { get; set; } = null!;
}
