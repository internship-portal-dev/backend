using NpgsqlTypes;

namespace InternManager.Models
{
    public enum FormStatusEnum
    {
        [PgName("pending")]
        pending,

        [PgName("approve_faculty")]
        approve_faculty,

        [PgName("approve")]
        approve,

        [PgName("reject")]
        reject
    }
}
