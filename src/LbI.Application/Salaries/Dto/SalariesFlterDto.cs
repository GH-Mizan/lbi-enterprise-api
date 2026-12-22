using LbI.Common;

namespace LbI.Salaries.Dto
{
    public class SalariesFlterDto: FilterBaseDto
    {
        public int? EmployeeId { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
    }
}
