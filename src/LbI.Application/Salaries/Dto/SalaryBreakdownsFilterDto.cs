using LbI.Common;

namespace LbI.Salaries.Dto
{
    public class SalaryBreakdownsFilterDto : FilterBaseDto
    {
        public int? Month { get; set; }
        public int? Year { get; set; }
    }
}
