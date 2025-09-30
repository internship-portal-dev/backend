using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Seminar
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Note { get; set; } = null!;

    public DateOnly WorkDay { get; set; }

    public string AccountId { get; set; } = null!;

    public virtual Account Account { get; set; } = null!;
}
