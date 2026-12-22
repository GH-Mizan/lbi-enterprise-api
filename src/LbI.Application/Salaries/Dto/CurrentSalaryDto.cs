namespace LbI.Salaries.Dto
{
    public class CurrentSalaryDto
    {
        public int? Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int Salary { get; set; }
        public string Remarks { get; set; }
    }
}
