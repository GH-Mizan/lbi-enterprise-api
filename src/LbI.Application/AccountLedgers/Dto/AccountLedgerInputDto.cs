using System;
using System.Collections.Generic;

namespace LbI.AccountLedgers.Dto
{
    public class AccountLedgerInputDto
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string AccountType { get; set; }
        public List<int> HeadIds { get; set; }
    }
}
