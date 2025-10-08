using NpgsqlTypes;

namespace InternManager.Models
{
    public enum InternStatusEnum
    {
        [PgName("active")] 
        Active, 

        [PgName("paused")]
        Paused,

        [PgName("done")]
        Done
    }
}