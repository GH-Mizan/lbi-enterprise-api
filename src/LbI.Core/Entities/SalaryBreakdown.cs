using Abp.Domain.Entities.Auditing;

namespace LbI.Entities
{
    public class SalaryBreakdown : FullAuditedEntity
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public int GrandTotal { get; set; }
        public string Remarks { get; set; }

    }
}
