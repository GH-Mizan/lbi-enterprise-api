using System;
using System.Collections.Generic;

namespace LbI.AccountLedgers.Dto
{
    public class AccountLedgersSummaryInputDto
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Type { get; set; }
        public int? ParentHeadId { get; set; }
        public List<int> ChildIds { get; set; }
    }
}
