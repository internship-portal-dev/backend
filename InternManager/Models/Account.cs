using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Account
{
    public string Id { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual Intern? Intern { get; set; }

    public virtual Lecturer? Lecturer { get; set; }

    public virtual RefreshToken? RefreshToken { get; set; }
}
