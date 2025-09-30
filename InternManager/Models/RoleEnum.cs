using NpgsqlTypes; 

namespace InternManager.Models
{
    public enum RoleEnum
    {
        [PgName("sinhvien")]
        sinhvien,

        [PgName("khoa")]
        khoa,

        [PgName("donvi")]
        donvi
    }
}