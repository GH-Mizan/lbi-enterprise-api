using Abp.Domain.Entities.Auditing;

namespace LbI.Entities
{
    public class CurrentSalary : FullAuditedEntity
    {
        public int EmployeeId { get; set; }
        public int Salary { get; set; }
        public string Remarks { get; set; }
    }
}
