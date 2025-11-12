namespace InternManager.Features.Intern.GetDetailsIntern
{
    public class DetailInternResponse
    {
        public PageInfo PageInfo { get; set; } = new();
        public List<InternDetail> Students { get; set; } = new();
    }

    public record PageInfo
    {
        public string? NextCursor { get; set; }
        public string? PrevCursor { get; set; }
        public bool NextPage { get; set; }
        public bool PrevPage { get; set; }
    }

    public record InternDetail
    {
        public string FullName { get; set; } = null!;
        public string StudentCode { get; set; } = null!;
        public string Class { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string IdCard { get; set; } = null!;
        public bool IsFirst { get; set; }
        public string Faculty { get; set; } = null!;
        public string Department { get; set; } = null!;
        public string Position { get; set; } = null!;
        public string Batch { get; set; } = null!;
        public string Status { get; set; } = null!;
        public int HoursTotals { get; set; }
    }
}
