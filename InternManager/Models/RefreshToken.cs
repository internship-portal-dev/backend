using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class RefreshToken
{
    public int Id { get; set; }

    public string IdAccount { get; set; } = null!;

    public string Value { get; set; } = null!;

    public DateTime? Exp { get; set; }

    public virtual Account IdAccountNavigation { get; set; } = null!;
}
