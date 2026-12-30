using LbI.Common;
using System;

namespace LbI.ManualDailyCashes.Dto
{
    public class DailyCashFilterDto : FilterBaseDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
