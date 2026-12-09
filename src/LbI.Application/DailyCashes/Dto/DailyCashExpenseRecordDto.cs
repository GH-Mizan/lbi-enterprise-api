using System;

namespace LbI.DailyCashes.Dto
{
    public class DailyCashExpenseRecordDto
    {
        public string Type { get; set; }
        public int Id { get; set; }
        public string Head { get; set; }
        public decimal Amount { get; set; }
        public Guid Uid { get; set; }
    }
}
