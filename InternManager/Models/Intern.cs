using System;
using System.Collections.Generic;

namespace InternManager.Models;

public partial class Intern
{
    public string Id { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Avatar { get; set; } = null!;

    public int Year { get; set; }

    public DateOnly Batch { get; set; }

    public InternStatusEnum Status { get; set; }

    public string Project { get; set; } = null!;

    public int FacultyId { get; set; }

    public int DepartmentId { get; set; }

    public string AccountId { get; set; } = null!;

    public virtual Account Account { get; set; } = null!;

    public virtual Department Department { get; set; } = null!;

    public virtual Faculty Faculty { get; set; } = null!;
}
