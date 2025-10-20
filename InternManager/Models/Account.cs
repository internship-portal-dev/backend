using System;
using System.Collections.Generic;

namespace InternManager.Models;

public class Account
{
    public string Id { get; set; } = null!;
    public string AccountCode { get; set; } = null!;
    public string Password { get; set; } = null!;
    public RoleEnum Role { get; set; }

    public virtual Intern? Intern { get; set; }

    public virtual Lecturer? Lecturer { get; set; }

    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
