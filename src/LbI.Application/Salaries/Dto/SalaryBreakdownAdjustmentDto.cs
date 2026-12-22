namespace LbI.Salaries.Dto
{
    public class SalaryBreakdownAdjustmentDto
    {
        public int EmployeeId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Amount { get; set; }
    }
}
