namespace LbI.Salaries.Dto
{

    public class SalaryProcessOutputDto
    {
        public int? SalaryMasterId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int? CurrentSalary { get; set; }
        public int TotalDays { get; set; }
        public int? WorkingDays { get; set; }
        public int? ActualSalary { get; set; }
        public int? PaidSalary { get; set; }
        public int? PayableSalary { get; set; }
        public int? AdvanceSalary { get; set; }

        public int? InitialActualSalary { get; set; }
        public int? InitialPaidSalary { get; set; }
        public int? InitialPayableSalary { get; set; }
        public int? InitialAdvanceSalary { get; set; }
        public bool FullPaid { get; set; }
        public string Remarks { get; set; }
    }
}
