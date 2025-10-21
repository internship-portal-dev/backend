using System;
using System.Collections.Generic;

namespace InternManager.Models;

public class Account
{
    public short Id { get; set; }
    public string AccountCode { get; set; } = null!;
    public string Password { get; set; } = null!;
    public RoleEnum Role { get; set; }

    public virtual Intern? IdInternNavi { get; set; }

    public virtual Lecturer? IdLecturerNavi { get; set; }

    public virtual ICollection<RefreshToken> IdRefreshTokensNavi { get; set; } = new List<RefreshToken>();
}
