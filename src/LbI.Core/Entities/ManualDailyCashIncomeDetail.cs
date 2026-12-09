using Abp.Domain.Entities.Auditing;
using System.ComponentModel.DataAnnotations.Schema;

namespace LbI.Entities
{
    public class ManualDailyCashIncomeDetail : FullAuditedEntity
    {
        public int ManualDailyCashId { get; set; }
        public int IncomeId { get; set; }
        public string Type { get; set; }
        public string Head { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Amount { get; set; }
    }
}
