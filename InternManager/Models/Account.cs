using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Account
{
    public string Id { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Role { get; set; } = null!;

    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
