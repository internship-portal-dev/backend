using NpgsqlTypes;

namespace InternManager.Models
{
    public enum RoleEnum
    {
        [PgName("sinhvien")]
        sinhvien,

        [PgName("giamsat")]
        giamsat,

        [PgName("khoa")]
        khoa,

        [PgName("donvi")]
        donvi,

        [PgName("admin")]
        admin
    }
}
