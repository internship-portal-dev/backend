using System;
using System.Collections.Generic;

namespace InternManager.Models;

public class RefreshToken
{
    public short Id { get; set; }
    public string Value { get; set; } = null!;
    public DateTime Exp { get; set; }
    public short IdAccount { get; set; }
    public virtual Account AccountNavi { get; set; } = null!;
}
