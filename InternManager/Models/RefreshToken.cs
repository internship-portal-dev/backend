using System;
using System.Collections.Generic;

namespace InternManager.Models;

public class RefreshToken
{
    public int Id { get; set; }
    public string Value { get; set; } = null!;
    public DateTime Exp { get; set; }
    public string IdAccount { get; set; } = null!;
    public virtual Account Account { get; set; } = null!;
}
