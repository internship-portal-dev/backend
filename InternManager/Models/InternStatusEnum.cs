using NpgsqlTypes;

namespace InternManager.Models
{
    public enum InternStatusEnum
    {
        [PgName("đang thực tập")] 
        DangThucTap, 

        [PgName("tạm ngưng")]
        TamNgung,

        [PgName("đã hoàn thành")]
        DaHoanThanh
    }
}