using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace LbI.Entities
{
    public class ManualDailyCash : FullAuditedEntity
    {
        public DateTime Date { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalIncome { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal PreviousCash { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Loan { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal IncomeGrandTotal { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalExpense { get; set; }
        
        [Column(TypeName = "decimal(10, 2)")]
        public decimal CashAvailable { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal LoanPaid { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal BankDeposit { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal CashDeposit { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Balance { get; set; }
        public string Remarks { get; set; }

    }
}
