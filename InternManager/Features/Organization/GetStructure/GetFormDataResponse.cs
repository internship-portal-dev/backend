namespace InternManager.Features.Organization.GetStructure
{
    public class GetFormDataResponse
    {
        public List<Faculty> Faculties { get; set; } = new();
        public List<Department> Departments { get; set; } = new();
        public List<Position> Positions { get; set; } = new();
    }

    public class Faculty
    {
        public short Id { get; set; }
        public string Name { get; set; } = null!;
    }

    public class Department
    {
        public short Id { get; set; }
        public string Name { get; set; } = null!;
        public short? IdFaculty { get; set; }
    }

    public class Position
    {
        public short Id { get; set; }
        public string Name { get; set; } = null!;
        public short IdDepartment { get; set; }
    }
}
