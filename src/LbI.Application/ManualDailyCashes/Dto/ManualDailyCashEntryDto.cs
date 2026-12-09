using System;
using System.Collections.Generic;

namespace LbI.ManualDailyCashes.Dto
{
    public class ManualDailyCashEntryDto
    {
        public ManualDailyCashDto DailyCash { get; set; }
        public List<ManualDailyCashIncomeDetailsDto> IncomeDetails { get; set; }
        public List<ManualDailyCashExpenseDetailsDto> ExpenseDetails { get; set; }
    }

    public class ManualDailyCashDto
    {
        public int? Id { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal PreviousCash { get; set; }
        public decimal Loan { get; set; }
        public decimal IncomeGrandTotal { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal CashAvailable { get; set; }
        public decimal LoanPaid { get; set; }
        public decimal BankDeposit { get; set; }
        public decimal CashDeposit { get; set; }
        public decimal Balance { get; set; }
        public string Remarks { get; set; }
    }

    public class ManualDailyCashExpenseDetailsDto
    {
        public int? Id { get; set; }
        public int? ManualDailyCashId { get; set; }
        public int ExpenseId { get; set; }
        public string Type { get; set; }
        public string Head { get; set; }
        public decimal Amount { get; set; }
        public Guid Uid { get; set; }
    }

    public class ManualDailyCashIncomeDetailsDto
    {
        public int? Id { get; set; }
        public int? ManualDailyCashId { get; set; }
        public int IncomeId { get; set; }
        public string Type { get; set; }
        public string Head { get; set; }
        public decimal Amount { get; set; }
        public Guid Uid { get; set; }
    }
}
