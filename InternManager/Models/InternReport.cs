using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class InternReport
{
    public int Id { get; set; }

    public string InternId { get; set; } = null!;

    public int ReportId { get; set; }

    public virtual Report Report { get; set; } = null!;
}
