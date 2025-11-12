using System.Collections.Generic;

namespace InternManager.Features.Intern.GetInternStats
{
    public class GetInternStatsResponse
    {
        public int Total { get; set; }
        public int Active { get; set; }
        public int Paused { get; set; }

    }
}
