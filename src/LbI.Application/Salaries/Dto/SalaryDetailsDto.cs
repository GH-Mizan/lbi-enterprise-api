using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LbI.Salaries.Dto
{
    public class SalaryDetailsViewDto
    {
        public string MonthName { get; set; }
        public int Year { get; set; }
        public List<SalaryDetailsDto> Details { get; set; }
    }
    public class SalaryDetailsDto
    {
        public int? SalaryMasterId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int CurrentSalary { get; set; }
        public int TotalDays { get; set; }
        public int WorkingDays { get; set; }
        public int ActualSalary { get; set; }
        public int PaidSalary { get; set; }
        public int PayableSalary { get; set; }
        public int AdvanceSalary { get; set; }
        public bool FullPaid { get; set; }
        public string Remarks { get; set; }
    }
}
