using System;
using System.Collections.Generic;

namespace LbI.AccountLedgers.Dto
{
    public class AccountLedgerDetailsOutputDto
    {
        public DateTime Date { get; set; }
        public int AccountHeadId { get; set; }
        public string AccountHead { get; set; }
        public decimal Amount { get; set; }
        public decimal Balance { get; set; }
    }

    public class AccountLedgerOutputDto
    {
        public int AccountHeadId { get; set; }
        public string AccountHead { get; set; }

        public List<AccountLedgerDetailsOutputDto> Details { get; set; }
    }
}
