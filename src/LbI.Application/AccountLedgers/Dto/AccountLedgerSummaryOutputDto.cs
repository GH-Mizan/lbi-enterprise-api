using LbI.Enums;

namespace LbI.AccountLedgers.Dto
{
    public class AccountLedgerSummaryOutputDto
    {
        public ParentAccountHead ParentId { get; set; }
        public string ParentHead { get; set; }
        public int? HeadId { get; set; }
        public string AccountHead { get; set; }
        public decimal Amount { get; set; }
    }
}
