using NpgsqlTypes;

namespace InternManager.Models
{
    public enum InternStatusEnum
    {
        [PgName("active")]
        active,

        [PgName("paused")]
        paused,

        [PgName("done")]
        done
    }
}
