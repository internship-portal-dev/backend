using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class RefreshToken
{
    public string IdUser { get; set; } = null!;

    public string Value { get; set; } = null!;

    public DateTime? Exp { get; set; }

    public virtual Account IdUserNavigation { get; set; } = null!;
}
