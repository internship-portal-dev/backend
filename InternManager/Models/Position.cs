namespace InternManager.Models
{
    public class Position
    {
        public short Id { get; set; }
        public string Name { get; set; } = null!;
        public short IdDepartment { get; set; }
        public virtual Department IdDepartmentNavi { get; set; } = null!;
        public virtual ICollection<Intern> IdInternsNavi { get; set; } = new List<Intern>();
    }
}
