using Abp.Domain.Entities.Auditing;

namespace LbI.Entities
{
    public class CurrentSalaryHistory : FullAuditedEntity
    {
        public int CurrentSalaryId { get; set; }
        public int EmployeeId { get; set; }
        public int Salary { get; set; }
        public string Remarks { get; set; }
    }
}
