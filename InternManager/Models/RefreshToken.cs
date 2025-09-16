using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class RefreshToken
{
    public int Id { get; set; }

    public string RefreshToken1 { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string AccountId { get; set; } = null!;

    public virtual Account Account { get; set; } = null!;
}
