using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Report
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Note { get; set; } = null!;

    public DateOnly WorkDay { get; set; }

    public virtual ICollection<InternReport> InternReports { get; set; } = new List<InternReport>();
}
